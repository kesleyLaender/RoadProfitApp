namespace RoadProfitApp.CLI.Domain;

public static class DomainPolicies
{
    public static ErrorOr<Success> ValidateOdometer(int? lastKnownOdometer, int currentOdometer, bool isConfirmed)
    {
        const int MaxOdometerJump = 200;

        if (lastKnownOdometer is not int lastOdometer)
            return Result.Success;

        if (currentOdometer < lastOdometer)
            return Error.Validation(
                $"Odometro informado é menor que o ultimo conhecido {lastOdometer}");

        int odometerJump = currentOdometer - lastOdometer;

        if (isConfirmed is false && odometerJump > MaxOdometerJump)
            return Error.Confirmation(
                $"Salto suspeito de {odometerJump} km no odometro em relação ao ultimo registrado {lastOdometer}");

        return Result.Success;
    }

    public static ErrorOr<DateTime> ResolveEventTime(int minutesAgo, DateTime now, bool isConfirmed)
    {
        const int MaxRetroactiveMinutes = 60;

        if (minutesAgo is 0)
            return now;

        if (isConfirmed is false && minutesAgo > MaxRetroactiveMinutes)
            return Error.Confirmation(
                $"Tempo retroativo suspeito {minutesAgo}");
        
        return now.AddMinutes(-minutesAgo);
    }
}
