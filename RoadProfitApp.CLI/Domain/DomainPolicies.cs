namespace RoadProfitApp.CLI.Domain;

public static class DomainPolicies
{
    public static ErrorOr<Success> ValidateOdometer(
        int? lastKnownOdometer,
        int currentOdometer,
        bool isConfirmed)
    {
        const int MaxOdometerJump = 200;

        if (lastKnownOdometer is not int lastOdometer)
            return Result.Success;

        var errors = new List<Error>();

        if(currentOdometer <= 0)
            errors.Add( Error.Validation(
                "Odometro deve ser maior que zero"));

        if (currentOdometer < lastOdometer && isConfirmed is false)
            errors.Add( Error.Confirmation(
                $"Odometro informado é menor que o ultimo conhecido {lastOdometer}"));

        int odometerJump = currentOdometer - lastOdometer;

        if (odometerJump > MaxOdometerJump && isConfirmed is false)
            errors.Add( Error.Confirmation(
                $"Salto suspeito de {odometerJump} km no odometro em relação ao ultimo registrado {lastOdometer}"));

        if (errors.Count > 0)
            return errors;

        return Result.Success;
    }

    public static ErrorOr<DateTime> ResolveEventTime(
        int minutesAgo,
        DateTime? lastEventAt,
        DateTime now,
        bool isConfirmed)
    {
        const int MaxRetroactiveMinutes = 60;

        var errors = new List<Error>();

        if(minutesAgo < 0)
            errors.Add( Error.Validation(
                "Minutos retroativos não pode ser menor que zero."));
        
        if (minutesAgo > MaxRetroactiveMinutes && isConfirmed is false)
            errors.Add( Error.Confirmation(
                $"Tempo retroativo suspeito {minutesAgo}"));

        var occurredAt = now.AddMinutes(-minutesAgo);
        
        if(occurredAt < lastEventAt && isConfirmed is false)
            errors.Add( Error.Confirmation(
                $"Data anterior ao ultimo registro conhecido {lastEventAt}"));

        if (errors.Count > 0)
            return errors;

        return occurredAt;
    }
}
