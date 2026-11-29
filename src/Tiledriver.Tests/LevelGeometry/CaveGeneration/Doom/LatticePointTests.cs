using Shouldly;
using Tiledriver.LevelGeometry;
using Tiledriver.LevelGeometry.CaveGeneration.Doom.SquareModel;

namespace Tiledriver.Tests.LevelGeometry.CaveGeneration.Doom;

public sealed class LatticePointTests
{
	[Test]
	public void ShouldNormalizeBottomMiddlePoint()
	{
		var below = new LatticePoint(new Position(0, 0), SquarePoint.TopMiddle);
		var above = new LatticePoint(new Position(0, 1), SquarePoint.BottomMiddle);

		below.ShouldBe(above);
	}

	[Test]
	public void ShouldNormalizeRightMiddlePoint()
	{
		var rightMiddleBefore = new LatticePoint(new Position(0, 0), SquarePoint.RightMiddle);
		var leftMiddleAfter = new LatticePoint(new Position(1, 0), SquarePoint.LeftMiddle);

		rightMiddleBefore.ShouldBe(leftMiddleAfter);
	}
}
