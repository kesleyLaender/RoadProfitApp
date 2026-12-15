namespace RoadProfitApp.CLI.Domain;

public static class DomainPolicies
{
    public static ErrorOr<Success> ValidateOdometer(
        int? lastKnownOdometer,
        int currentOdometer,
        bool isConfirmed)
    {
        const int MaxOdometerJump = 200;

        if(currentOdometer <= 0)
            return Error.Validation(
                 "Odometro deve ser maior que zero");

        if (lastKnownOdometer is int lastOdometer)
        {
            int odometerJump = currentOdometer - lastOdometer;

            if (currentOdometer < lastOdometer && isConfirmed is false)
                return Error.Confirmation(
                    $"Odometro informado é menor que o ultimo conhecido {lastOdometer}");

            if (odometerJump > MaxOdometerJump && isConfirmed is false)
                return Error.Confirmation(
                    $"Salto suspeito de {odometerJump} km no odometro em relação ao ultimo registrado {lastOdometer}");
        }
        return Result.Success;
    }

    public static ErrorOr<DateTime> ResolveEventTime(
        int? minutesAgo,
        DateTime? lastEventAt,
        DateTime now,
        bool isConfirmed)
    {
        const int MaxRetroactiveMinutes = 60;
        DateTime occurredAt;
        if(minutesAgo is int minutes)
        {
            if(minutes <= 0)
                return Error.Validation(
                    "Minutos retroativos deve ser maior que zero.");

            if (minutes > MaxRetroactiveMinutes && isConfirmed is false)
                return Error.Confirmation(
                    $"Tempo retroativo suspeito {minutesAgo}");

            occurredAt = now.AddMinutes(-minutes);
        }
        else { occurredAt = now; }

        if(lastEventAt is not null &&
           occurredAt < lastEventAt &&
           isConfirmed is false)
            return Error.Confirmation(
                $"Data anterior ao ultimo registro conhecido: {lastEventAt}");

        return occurredAt;
    }
}