using Shouldly;
using Tiledriver.LevelGeometry;
using Tiledriver.LevelGeometry.Lighting;

namespace Tiledriver.Tests.LevelGeometry.Lighting;

public sealed class LightDefinitionTests
{
	public static class LightDefinitionTestData
	{
		public static IEnumerable<(Position, LightHeight, int FloorBrightness, int CeilingBrightness)> GetCases()
		{
			// These are not really "tests"
			// It's really checking how the light falls off

			yield return (new Position(3, 3), LightHeight.Middle, 6, 6);
			yield return (new Position(3, 3), LightHeight.Floor, 6, 4);
			yield return (new Position(3, 3), LightHeight.Ceiling, 4, 6);

			yield return (new Position(2, 3), LightHeight.Middle, 3, 3);
			yield return (new Position(2, 2), LightHeight.Middle, 1, 1);
		}
	}

	[Test]
	[MethodDataSource(typeof(LightDefinitionTestData), nameof(LightDefinitionTestData.GetCases))]
	public void ShouldCalculateBrightnessAtLocation(
		Position location,
		LightHeight height,
		int floorBrightness,
		int ceilingBrightness
	)
	{
		var light = new LightDefinition(Center: new Position(3, 3), Brightness: 6, Radius: 2, Height: height);

		light.GetBrightness(location).ShouldBe((floorBrightness, ceilingBrightness));
	}
}
