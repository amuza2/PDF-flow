using PdfToolbox.Models;
using PdfToolbox.Services;
using PdfToolbox.ViewModels;
using NSubstitute;

namespace PdfToolbox.Tests.ViewModels;

public class StampViewModelTests
{
    [Fact]
    public void DefaultState_IsDraft()
    {
        var pdfService = Substitute.For<IPdfService>();
        var vm = new StampViewModel(pdfService, "/tmp/test.pdf");

        Assert.Equal(StampType.Draft, vm.SelectedStamp);
        Assert.Equal(0.3, vm.Opacity);
        Assert.False(vm.IsProcessing);
    }

    [Fact]
    public void SelectedStamp_CanBeChanged()
    {
        var pdfService = Substitute.For<IPdfService>();
        var vm = new StampViewModel(pdfService, "/tmp/test.pdf");

        vm.SelectedStamp = StampType.Confidential;
        Assert.Equal(StampType.Confidential, vm.SelectedStamp);
    }

    [Fact]
    public void Opacity_CanBeChanged()
    {
        var pdfService = Substitute.For<IPdfService>();
        var vm = new StampViewModel(pdfService, "/tmp/test.pdf");

        vm.Opacity = 0.8;
        Assert.Equal(0.8, vm.Opacity);
    }
}
