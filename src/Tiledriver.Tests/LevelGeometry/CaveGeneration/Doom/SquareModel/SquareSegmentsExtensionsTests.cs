using Shouldly;
using Tiledriver.LevelGeometry.CaveGeneration.Doom.SquareModel;

namespace Tiledriver.Tests.LevelGeometry.CaveGeneration.Doom.SquareModel;

public sealed class SquareSegmentsExtensionsTests
{
	[Test]
	[Arguments(SquareSegment.LowerLeftInner, SquareSegments.LowerLeftInner)]
	[Arguments(SquareSegment.LowerLeftOuter, SquareSegments.LowerLeftOuter)]
	[Arguments(SquareSegment.LowerRightInner, SquareSegments.LowerRightInner)]
	[Arguments(SquareSegment.LowerRightOuter, SquareSegments.LowerRightOuter)]
	[Arguments(SquareSegment.UpperLeftInner, SquareSegments.UpperLeftInner)]
	[Arguments(SquareSegment.UpperLeftOuter, SquareSegments.UpperLeftOuter)]
	[Arguments(SquareSegment.UpperRightInner, SquareSegments.UpperRightInner)]
	[Arguments(SquareSegment.UpperRightOuter, SquareSegments.UpperRightOuter)]
	public void ShouldConvertSquareSegmentEnumToSegments(SquareSegment segment, SquareSegments expectedSegments) =>
		segment.ToSquareSegments().ShouldBe(expectedSegments);
}
