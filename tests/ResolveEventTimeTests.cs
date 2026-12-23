using RoadProfit.Domain;
using Xunit;

namespace RoadProfit.Tests;

public class ResolveEventTimeTests
{
	private readonly DateTime now = new(2026,12,23,12,0,0);

	[Fact]
	public void WhenMinutesAgoAndLastEventIsNull_ShouldReturnNow()
	{
		DateTime? lastEventAt = null;
		int? minutesAgo = null;
		bool isConfirmed = false;
	
		var result = Policy.ResolveEventTime(
			minutesAgo,
			lastEventAt,
			now,
			isConfirmed
		);
	
		Assert.True(result.IsSuccess);
		Assert.Equal(now, result.Value);
	}

	[Theory]
	[InlineData(true, true)]
	[InlineData(false, false)]
	public void WhenLastEventIsFuture_ShouldRespectConfirmation(bool isConfirmed, bool expectedResult)
	{
		int? minutesAgo = null;
		DateTime? lastEventAt = now.AddDays(1);

		var result = Policy.ResolveEventTime(
			minutesAgo,
			lastEventAt,
			now,
			isConfirmed
		);

		Assert.Equal(expectedResult, result.IsSuccess);
		
		if(expectedResult is true)
			Assert.Equal(now, result.Value);
	}

	[Theory]
	[InlineData(-1)]
	[InlineData(0)]
	public void WhenMinutesAgoIsZeroOrNegative_ShouldFail(int? minutesAgo)
	{
		DateTime lastEventAt = now.AddDays(-1);
		bool isConfirmed = true;

		var result = Policy.ResolveEventTime(
			minutesAgo,
			lastEventAt,
			now,
			isConfirmed
		);

		Assert.True(result.IsFailure);
	}

	[Theory]
	[InlineData(61, false, false)]
	[InlineData(61, true, true)]
	public void WhenMinutesAgoExceedsLimit_ShouldRespectConfirmation(int? minutesAgo, bool isConfirmed, bool expectedResult)
	{
		DateTime lastEventAt = now.AddDays(-1);

		var result = Policy.ResolveEventTime(
			minutesAgo,
			lastEventAt,
			now,
			isConfirmed
		);

		Assert.Equal(expectedResult, result.IsSuccess);
		
		if(expectedResult is true)
		{
			if(minutesAgo is int minutes)
			Assert.Equal(now.AddMinutes(-minutes), result.Value);
		}
	}

	[Theory]
	[InlineData(10, false, true)]
	[InlineData(-9, false, false)]
	[InlineData(-9, true, true)]
	public void WhenMinutesAgoIsValid_ShouldRespectConfirmation(
		int lastEventAtOffSetMinutes,
		bool isConfirmed,
		bool expectedResult)	
	{
		int? minutesAgo = 10;
		DateTime lastEventAt = now.AddMinutes(-lastEventAtOffSetMinutes);

		var result = Policy.ResolveEventTime(
			minutesAgo,
			lastEventAt,
			now,
			isConfirmed
		);

		Assert.Equal(expectedResult, result.IsSuccess);

		if(expectedResult is true && minutesAgo is int minutes)
		Assert.Equal(now.AddMinutes(-minutes), result.Value);
	}
}
