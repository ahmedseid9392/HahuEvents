using HahuEvents.BusinessApi.DTOs;
using HahuEvents.BusinessApi.Interfaces;
using HahuEvents.Data.Entities;

namespace HahuEvents.BusinessApi.Services;

public sealed class RegistrationService : IRegistrationService
{
    private static readonly string[] AttendanceStatuses =
        { "Present", "Absent", "NotMarked" };

    private readonly IRegistrationRepository _repository;

    public RegistrationService(IRegistrationRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<RegistrationResponseDto>?> GetForEventAsync(
        int eventId,
        int organizerId,
        CancellationToken cancellationToken)
    {
        if (eventId <= 0 || organizerId <= 0)
            return null;

        var eventEntity = await _repository.GetEventForOrganizerAsync(
            eventId,
            organizerId,
            cancellationToken);

        if (eventEntity is null)
            return null;

        var registrations = await _repository.GetForEventAsync(
            eventId,
            cancellationToken);
        return registrations.Select(MapToResponse).ToList();
    }

    public async Task<RegistrationCreateResult> RegisterAsync(
        int eventId,
        int organizerId,
        CreateParticipantRegistrationRequestDto request,
        CancellationToken cancellationToken)
    {
        var eventEntity = await _repository.GetEventForOrganizerAsync(
            eventId,
            organizerId,
            cancellationToken);

        if (eventEntity is null)
            return new(null, RegistrationFailure.EventNotFound);

        if (eventEntity.Status.Equals("Cancelled", StringComparison.OrdinalIgnoreCase))
            return new(null, RegistrationFailure.EventCancelled);

        var participant = await _repository.GetParticipantByEmailAsync(
            request.Email.Trim(),
            cancellationToken);

        if (participant is null)
        {
            participant = new Participant
            {
                FullName = request.FullName.Trim(),
                Email = request.Email.Trim(),
                Phone = request.Phone.Trim()
            };
        }

        if (await _repository.RegistrationExistsAsync(
            eventId,
            participant.Id,
            cancellationToken))
        {
            return new(null, RegistrationFailure.AlreadyRegistered);
        }

        if (await _repository.GetRegistrationCountAsync(eventId, cancellationToken)
            >= eventEntity.Capacity)
        {
            return new(null, RegistrationFailure.EventFull);
        }

        var registration = new Registration
        {
            EventId = eventId,
            Participant = participant,
            RegistrationDate = DateTime.UtcNow,
            Status = "Pending",
            AttendanceStatus = "NotMarked"
        };

        await _repository.AddAsync(registration, cancellationToken);

        return new(MapToResponse(registration), null);
    }

    public async Task<RegistrationResponseDto?> UpdateAttendanceAsync(
        int eventId,
        int organizerId,
        int registrationId,
        string attendanceStatus,
        CancellationToken cancellationToken)
    {
        if (eventId <= 0 || organizerId <= 0 || registrationId <= 0)
            return null;

        var normalizedStatus = NormalizeAttendanceStatus(attendanceStatus);

        var eventEntity = await _repository.GetEventForOrganizerAsync(
            eventId,
            organizerId,
            cancellationToken);

        if (eventEntity is null)
            return null;

        var registration = await _repository.GetRegistrationAsync(
            eventId,
            registrationId,
            cancellationToken);

        if (registration is null)
            return null;

        registration.AttendanceStatus = normalizedStatus;
        await _repository.SaveChangesAsync(cancellationToken);

        return MapToResponse(registration);
    }

    private static string NormalizeAttendanceStatus(string attendanceStatus)
    {
        var normalized = AttendanceStatuses.FirstOrDefault(
            status => status.Equals(
                attendanceStatus?.Trim(),
                StringComparison.OrdinalIgnoreCase));

        return normalized ?? throw new ArgumentException(
            "Invalid attendance status. Use Present, Absent, or NotMarked.");
    }

    private static RegistrationResponseDto MapToResponse(Registration registration)
    {
        return new RegistrationResponseDto(
            registration.Id,
            registration.EventId,
            registration.Participant.FullName,
            registration.Participant.Email,
            registration.Participant.Phone,
            new DateTimeOffset(
                DateTime.SpecifyKind(registration.RegistrationDate, DateTimeKind.Utc)),
            registration.Status,
            registration.AttendanceStatus);
    }
}
