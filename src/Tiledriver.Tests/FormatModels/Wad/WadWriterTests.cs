using System.IO;
using System.Text;
using System.Threading.Tasks;
using Tiledriver.DemoMaps.Wolf3D;
using Tiledriver.FormatModels.Wad;
using Tiledriver.FormatModels.Wad.StreamExtensions;

namespace Tiledriver.Tests.FormatModels.Wad;

public sealed class WadWriterTests
{
	[Test]
	public async Task ShouldCreateWadFile()
	{
		var fileInfo = new FileInfo(Path.GetTempFileName());
		try
		{
			var lumps = new List<ILump>
			{
				new Marker("MAP01"),
				new UwmfLump("TEXTMAP", ThingDemoMap.Create()),
				new Marker("ENDMAP"),
			};
			WadWriter.SaveTo(lumps, fileInfo.FullName);

			using var wad = WadReader.Read(fileInfo.FullName);
			await Assert.That(wad.Type).IsEqualTo(WadType.Pwad);
			await Assert.That(wad.Count).IsEqualTo(3);
		}
		finally
		{
			if (fileInfo.Exists)
			{
				fileInfo.Delete();
			}
		}
	}

	[Test]
	public async Task ShouldWriteRequestedIwadTypeWhenSavingToFile()
	{
		var fileInfo = new FileInfo(Path.GetTempFileName());
		try
		{
			WadWriter.SaveTo([new Marker("START")], fileInfo.FullName, WadType.Iwad);

			using var wad = WadReader.Read(fileInfo.FullName);
			await Assert.That(wad.Type).IsEqualTo(WadType.Iwad);
		}
		finally
		{
			if (fileInfo.Exists)
			{
				fileInfo.Delete();
			}
		}
	}

	[Test]
	public async Task ShouldWriteRequestedIwadTypeWhenWritingToStream()
	{
		using var stream = new MemoryStream();

		WadWriter.WriteTo([new Marker("START")], stream, WadType.Iwad);

		stream.Position = 0;
		await Assert.That(stream.ReadText(4)).IsEqualTo("IWAD");
	}

	[Test]
	public async Task ShouldWriteExpectedDirectoryMetadata()
	{
		using var stream = new MemoryStream();

		WadWriter.WriteTo([new DataLump("DATA", [1, 2, 3]), new Marker("END")], stream);

		stream.Position = 0;
		await Assert.That(stream.ReadText(4)).IsEqualTo("PWAD");
		await Assert.That(stream.ReadInt()).IsEqualTo(2);
		await Assert.That(stream.ReadInt()).IsEqualTo(15);
		await Assert.That(ReadBytes(stream, 3)).IsEquivalentTo(new byte[] { 1, 2, 3 });
		await Assert.That(stream.ReadInt()).IsEqualTo(12);
		await Assert.That(stream.ReadInt()).IsEqualTo(3);
		await Assert
			.That(Encoding.ASCII.GetString(ReadBytes(stream, LumpName.MaxLength)).TrimEnd('\0'))
			.IsEqualTo("DATA");
		await Assert.That(stream.ReadInt()).IsEqualTo(15);
		await Assert.That(stream.ReadInt()).IsEqualTo(0);
		await Assert
			.That(Encoding.ASCII.GetString(ReadBytes(stream, LumpName.MaxLength)).TrimEnd('\0'))
			.IsEqualTo("END");
	}

	[Test]
	[Arguments("")]
	[Arguments(" ")]
	public void ShouldRejectBlankFilePath(string filePath)
	{
		Assert.Throws<ArgumentException>(() => WadWriter.SaveTo([], filePath));
	}

	[Test]
	public void ShouldRejectNonWritableStream()
	{
		using var stream = new NonWritableMemoryStream();

		Assert.Throws<ArgumentException>(() => WadWriter.WriteTo([], stream));
	}

	[Test]
	public void ShouldRejectNonSeekableStream()
	{
		using var stream = new NonSeekableMemoryStream();

		Assert.Throws<ArgumentException>(() => WadWriter.WriteTo([], stream));
	}

	private sealed class NonWritableMemoryStream : MemoryStream
	{
		public override bool CanWrite => false;

		public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();
	}

	private sealed class NonSeekableMemoryStream : MemoryStream
	{
		public override bool CanSeek => false;

		public override long Seek(long offset, SeekOrigin loc) => throw new NotSupportedException();

		public override long Position
		{
			get => throw new NotSupportedException();
			set => throw new NotSupportedException();
		}
	}

	private static byte[] ReadBytes(Stream stream, int length)
	{
		if (length < 0)
		{
			throw new ArgumentOutOfRangeException(nameof(length));
		}

		var data = new byte[length];
		stream.ReadExactly(data);
		return data;
	}
}
