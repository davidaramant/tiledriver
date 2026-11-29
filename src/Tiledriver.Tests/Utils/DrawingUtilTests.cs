using Shouldly;
using Tiledriver.LevelGeometry;
using Tiledriver.Utils;

namespace Tiledriver.Tests.Utils;

public sealed class DrawingUtilTests
{
	public static class BresenhamTestData
	{
		public static IEnumerable<(Position, IReadOnlyCollection<Position>)> GetCases()
		{
			// Right, left, Up, Down
			yield return (new Position(4, 2), [new(2, 2), new(3, 2), new(4, 2)]);
			yield return (new Position(0, 2), [new(0, 2), new(1, 2), new(2, 2)]);
			yield return (new Position(2, 0), [new(2, 0), new(2, 1), new(2, 2)]);
			yield return (new Position(2, 4), [new(2, 2), new(2, 3), new(2, 4)]);

			// UpRight, UpLeft, DownLeft, DownRight
			yield return (new Position(4, 0), [new(2, 2), new(3, 1), new(4, 0)]);
			yield return (new Position(0, 0), [new(0, 0), new(1, 1), new(2, 2)]);
			yield return (new Position(0, 4), [new(0, 4), new(1, 3), new(2, 2)]);
			yield return (new Position(4, 4), [new(2, 2), new(3, 3), new(4, 4)]);
		}
	}

	[Test]
	[MethodDataSource(typeof(BresenhamTestData), nameof(BresenhamTestData.GetCases))]
	public void ShouldDrawLineFromStartToEnd(Position destination, IReadOnlyCollection<Position> expected)
	{
		var center = new Position(2, 2);

		DrawingUtil.BresenhamLine(center, destination).ShouldBe(expected);
	}
}
