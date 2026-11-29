using Moq;
using Tiledriver.FormatModels;
using Tiledriver.FormatModels.MapInfo.Reading;

namespace Tiledriver.Tests.FormatModels.MapInfo.Reading;

public sealed class MapDeclarationReaderTests
{
	[Test]
	public void ShouldParseWolfCommonMapInfo()
	{
		using var stream = TestFile.MapInfo.wolfcommon;
		var lookup = MapDeclarationReader.Read(stream, Mock.Of<IResourceProvider>());
	}

	[Test]
	public void ShouldParseWolf3DMapInfo()
	{
		var mockProvider = new Mock<IResourceProvider>();
		mockProvider.Setup(_ => _.Lookup("mapinfo/wolfcommon.txt")).Returns(TestFile.MapInfo.wolfcommon);

		using var stream = TestFile.MapInfo.wolf3d;

		var lookup = MapDeclarationReader.Read(stream, mockProvider.Object);
	}

	[Test]
	public void ShouldParseSpearMapInfo()
	{
		var mockProvider = new Mock<IResourceProvider>();
		mockProvider.Setup(_ => _.Lookup("mapinfo/wolfcommon.txt")).Returns(TestFile.MapInfo.wolfcommon);

		using var stream = TestFile.MapInfo.spear;

		var lookup = MapDeclarationReader.Read(stream, mockProvider.Object);
	}
}
