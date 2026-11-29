using Shouldly;
using Tiledriver.LevelGeometry.CaveGeneration;
using Tiledriver.LevelGeometry.CaveGeneration.Doom.SquareModel;

namespace Tiledriver.Tests.LevelGeometry.CaveGeneration.Doom.SquareModel;

public sealed class CornerTests
{
	[Test]
	[Arguments(Corners.LowerLeft, SquareSegments.Corner_LowerLeft)]
	[Arguments(Corners.LowerRight, SquareSegments.Corner_LowerRight)]
	[Arguments(Corners.UpperRight, SquareSegments.Corner_UpperRight)]
	[Arguments(Corners.UpperLeft, SquareSegments.Corner_UpperLeft)]
	[Arguments(Corners.None, SquareSegments.None)]
	[Arguments(Corners.All, SquareSegments.All)]
	[Arguments(Corners.Upper, SquareSegments.Corners_Upper)]
	[Arguments(Corners.Lower, SquareSegments.Corners_Lower)]
	[Arguments(Corners.Left, SquareSegments.Corners_Left)]
	[Arguments(Corners.Right, SquareSegments.Corners_Right)]
	[Arguments(Corners.AllButLowerLeft, SquareSegments.Corners_AllButLowerLeft)]
	[Arguments(Corners.AllButLowerRight, SquareSegments.Corners_AllButLowerRight)]
	[Arguments(Corners.AllButUpperLeft, SquareSegments.Corners_AllButUpperLeft)]
	[Arguments(Corners.AllButUpperRight, SquareSegments.Corners_AllButUpperRight)]
	[Arguments(Corners.UpperLeftAndLowerRight, SquareSegments.Corners_UpperLeftAndLowerRight)]
	[Arguments(Corners.UpperRightAndLowerLeft, SquareSegments.Corners_UpperRightAndLowerLeft)]
	public void ShouldConvertCornersToSquareSegments(Corners corners, SquareSegments expectedSegments) =>
		corners.ToSquareSegments().ShouldBe(expectedSegments);
}
