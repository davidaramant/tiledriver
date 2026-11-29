using Shouldly;
using Tiledriver.Extensions.Directions;
using Tiledriver.LevelGeometry;

namespace Tiledriver.Tests.Extensions;

public sealed class DirectionExtensionTests
{
	[Test]
	[Arguments(0, 0, 3, 3, 2)] // Top Left
	[Arguments(1, 0, 3, 3, 3)] // Top Middle
	[Arguments(2, 0, 3, 3, 2)] // Top Right
	[Arguments(0, 1, 3, 3, 3)] // Middle Left
	[Arguments(1, 1, 3, 3, 4)] // Middle Middle
	[Arguments(2, 1, 3, 3, 3)] // Middle Right
	[Arguments(0, 2, 3, 3, 2)] // Bottom Left
	[Arguments(1, 2, 3, 3, 3)] // Bottom Middle
	[Arguments(2, 2, 3, 3, 2)] // Bottom Right
	public void ShouldReturnValidAdjacentPoints(int x, int y, int width, int height, int expectedAdjacent)
	{
		var location = new Position(x, y);
		var bounds = new Size(width, height);

		location.GetAdjacentPoints(bounds, clockWise: false, start: Direction.East).Count().ShouldBe(expectedAdjacent);
	}

	[Test]
	public void ShouldReturnPointsInDefaultOrder()
	{
		VerifyDirections(
			clockWise: false,
			start: Direction.East,
			expectedDirections: [Direction.East, Direction.North, Direction.West, Direction.South]
		);
	}

	[Test]
	public void ShouldReturnPointsInReversedOrder()
	{
		VerifyDirections(
			clockWise: true,
			start: Direction.West,
			expectedDirections: [Direction.West, Direction.North, Direction.East, Direction.South]
		);
	}

	[Test]
	public void ShouldGetDirectionsInCounterClockwiseOrder()
	{
		var actual = DirectionExtensions.GetDirections(start: Direction.North, clockWise: false).ToArray();
		var expected = new[] { Direction.North, Direction.West, Direction.South, Direction.East };

		actual.ShouldBe(expected);
	}

	[Test]
	public void ShouldGetDirectionsInClockwiseOrder()
	{
		var actual = DirectionExtensions.GetDirections(start: Direction.North, clockWise: true).ToArray();
		var expected = new[] { Direction.North, Direction.East, Direction.South, Direction.West };

		actual.ShouldBe(expected);
	}

	private static void VerifyDirections(bool clockWise, Direction start, IEnumerable<Direction> expectedDirections)
	{
		var directions = new Position(1, 1)
			.GetAdjacentPoints(new Size(3, 3), clockWise: clockWise, start: start)
			.Select(tuple => tuple.direction)
			.ToArray();

		directions.ShouldBe(expectedDirections);
	}
}
