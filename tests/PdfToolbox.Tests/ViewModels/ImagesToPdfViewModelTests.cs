using PdfToolbox.Services;
using PdfToolbox.ViewModels;
using NSubstitute;

namespace PdfToolbox.Tests.ViewModels;

public class ImagesToPdfViewModelTests
{
    [Fact]
    public void DefaultState_NoImages()
    {
        var pdfService = Substitute.For<IPdfService>();
        var vm = new ImagesToPdfViewModel(pdfService);

        Assert.Empty(vm.ImagePaths);
        Assert.Equal("No images added", vm.ImageCountText);
        Assert.False(vm.IsProcessing);
    }

    [Fact]
    public void RemoveImage_RemovesFromCollection()
    {
        var pdfService = Substitute.For<IPdfService>();
        var vm = new ImagesToPdfViewModel(pdfService);

        vm.ImagePaths.Add("/tmp/a.png");
        vm.ImagePaths.Add("/tmp/b.png");

        vm.RemoveImage("/tmp/a.png");

        Assert.Single(vm.ImagePaths);
        Assert.Equal("/tmp/b.png", vm.ImagePaths[0]);
    }

    [Fact]
    public void MoveImageUp_MovesCorrectly()
    {
        var pdfService = Substitute.For<IPdfService>();
        var vm = new ImagesToPdfViewModel(pdfService);

        vm.ImagePaths.Add("/tmp/a.png");
        vm.ImagePaths.Add("/tmp/b.png");

        vm.MoveImageUp("/tmp/b.png");

        Assert.Equal("/tmp/b.png", vm.ImagePaths[0]);
        Assert.Equal("/tmp/a.png", vm.ImagePaths[1]);
    }

    [Fact]
    public void MoveImageDown_MovesCorrectly()
    {
        var pdfService = Substitute.For<IPdfService>();
        var vm = new ImagesToPdfViewModel(pdfService);

        vm.ImagePaths.Add("/tmp/a.png");
        vm.ImagePaths.Add("/tmp/b.png");

        vm.MoveImageDown("/tmp/a.png");

        Assert.Equal("/tmp/b.png", vm.ImagePaths[0]);
        Assert.Equal("/tmp/a.png", vm.ImagePaths[1]);
    }

    [Fact]
    public void MoveImageUp_FirstItem_DoesNothing()
    {
        var pdfService = Substitute.For<IPdfService>();
        var vm = new ImagesToPdfViewModel(pdfService);

        vm.ImagePaths.Add("/tmp/a.png");
        vm.ImagePaths.Add("/tmp/b.png");

        vm.MoveImageUp("/tmp/a.png");

        Assert.Equal("/tmp/a.png", vm.ImagePaths[0]);
    }

    [Fact]
    public void MoveImageDown_LastItem_DoesNothing()
    {
        var pdfService = Substitute.For<IPdfService>();
        var vm = new ImagesToPdfViewModel(pdfService);

        vm.ImagePaths.Add("/tmp/a.png");
        vm.ImagePaths.Add("/tmp/b.png");

        vm.MoveImageDown("/tmp/b.png");

        Assert.Equal("/tmp/b.png", vm.ImagePaths[1]);
    }
}
