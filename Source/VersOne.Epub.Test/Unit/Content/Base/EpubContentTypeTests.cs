namespace VersOne.Epub.Test.Unit.Content.Base
{
    public class EpubContentTypeTests
    {
        [Fact(DisplayName = "IsContentDocumentType should return true only for XHTML and SVG content document types")]
        public void IsContentDocumentTypeTest()
        {
            Assert.True(EpubContentTypeUtils.IsContentDocumentType(EpubContentType.XHTML_1_1));
            Assert.True(EpubContentTypeUtils.IsContentDocumentType(EpubContentType.IMAGE_SVG));
            foreach (EpubContentType contentType in Enum.GetValues<EpubContentType>())
            {
                if (contentType != EpubContentType.XHTML_1_1 && contentType != EpubContentType.IMAGE_SVG)
                {
                    Assert.False(EpubContentTypeUtils.IsContentDocumentType(contentType));
                }
            }
        }
    }
}
