using RoadProfit.Domain;
using Xunit;

namespace RoadProfit.Tests;

public class ValidateOdometerTests
{

	[Fact]
	public void WhenLastOdometerIsNull_ShouldSucceed()
	{
		int? lastOdometer = null;
		int currentOdometer = 1000;
		bool isConfirmed = false;

		var result = Policy.ValidateOdometer(
			lastOdometer,
			currentOdometer,
			isConfirmed
		);
		
		Assert.True(result.IsSuccess);		
	}

	[Theory]
	[InlineData(false,false)]
	[InlineData(true,true)]
	public void WhenOdometerRegressed_ShouldRespectConfirmation(bool isConfirmed, bool expectedResult)
	{
		int? lastOdometer = 1000;
		int currentOdometer = 500;

		var result = Policy.ValidateOdometer(
			lastOdometer,
			currentOdometer,
			isConfirmed
		);

		Assert.Equal(expectedResult, result.IsSuccess);
	}

	[Theory]
	[InlineData(0,false)]
	[InlineData(-1,true)]
	public void WhenCurrentOdometerIsZeroOrNegative_ShouldFail(int currentOdometer,bool isConfirmed)
	{
		int? lastOdometer = 1000;

		var result = Policy.ValidateOdometer(
			lastOdometer,
			currentOdometer,
			isConfirmed
		);

		Assert.True(result.IsFailure);
	}

	[Theory]
	[InlineData(false,false)]
	[InlineData(true,true)]
	public void WhenOdometerJumpExceedsLimit_ShouldRespectConfirmation(bool isConfirmed, bool expectedResult)
	{
		int? lastOdometer = 1000;
		int currentOdometer = 1300;

		var result = Policy.ValidateOdometer(
			lastOdometer,
			currentOdometer,
			isConfirmed
		);

		Assert.Equal(expectedResult, result.IsSuccess);
	}
}


