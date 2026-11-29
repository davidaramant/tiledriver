using Shouldly;
using Tiledriver.LevelGeometry.CaveGeneration.Doom;

namespace Tiledriver.Tests.LevelGeometry.CaveGeneration.Doom;

public sealed class SectorDescriptionTests
{
	[Test]
	public void ShouldIdentifyOutsideOfLevel()
	{
		SectorDescription.OutsideLevel.IsOutsideLevel.ShouldBeTrue();
		new SectorDescription(HeightLevel: 2).IsOutsideLevel.ShouldBeFalse();
	}

	[Test]
	public void ShouldConsiderTheOutSideToBeLarger()
	{
		var d = new SectorDescription(HeightLevel: 2);
		var outside = SectorDescription.OutsideLevel;

		d.ShouldBeLessThan(outside);
		outside.ShouldBeGreaterThan(d);
	}

	[Test]
	public void ShouldSortCorrectly()
	{
		var d1 = new SectorDescription(HeightLevel: 2);
		var d2 = new SectorDescription(HeightLevel: 3);

		d1.ShouldBeLessThan(d2);
		d2.ShouldBeGreaterThan(d1);
	}
}
