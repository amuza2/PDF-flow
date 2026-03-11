using PdfToolbox.Services;
using PdfToolbox.ViewModels;
using NSubstitute;

namespace PdfToolbox.Tests.ViewModels;

public class HeaderFooterViewModelTests
{
    [Fact]
    public void DefaultState_IsFooter()
    {
        var pdfService = Substitute.For<IPdfService>();
        var vm = new HeaderFooterViewModel(pdfService, "/tmp/test.pdf");

        Assert.False(vm.IsHeader);
        Assert.Equal(10, vm.FontSize);
        Assert.Equal("#000000", vm.Color);
        Assert.Equal(string.Empty, vm.LeftText);
        Assert.Equal(string.Empty, vm.CenterText);
        Assert.Equal(string.Empty, vm.RightText);
        Assert.False(vm.IsProcessing);
    }

    [Fact]
    public void TextFields_CanBeSet()
    {
        var pdfService = Substitute.For<IPdfService>();
        var vm = new HeaderFooterViewModel(pdfService, "/tmp/test.pdf");

        vm.LeftText = "{date}";
        vm.CenterText = "Title";
        vm.RightText = "Page {n} of {total}";

        Assert.Equal("{date}", vm.LeftText);
        Assert.Equal("Title", vm.CenterText);
        Assert.Equal("Page {n} of {total}", vm.RightText);
    }

    [Fact]
    public void IsHeader_CanBeToggled()
    {
        var pdfService = Substitute.For<IPdfService>();
        var vm = new HeaderFooterViewModel(pdfService, "/tmp/test.pdf");

        vm.IsHeader = true;
        Assert.True(vm.IsHeader);
    }
}
