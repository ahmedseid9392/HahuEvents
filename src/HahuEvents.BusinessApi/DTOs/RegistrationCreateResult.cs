namespace HahuEvents.BusinessApi.DTOs;

public enum RegistrationFailure
{
    EventNotFound,
    EventCancelled,
    EventFull,
    AlreadyRegistered
}

public sealed record RegistrationCreateResult(
    RegistrationResponseDto? Registration,
    RegistrationFailure? Failure);
