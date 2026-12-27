using static VersOne.Epub.Test.Unit.TestData.TestEpubData;

namespace VersOne.Epub.Test.Unit.TestData
{
    internal static class TestEpubNavigation
    {
        public static List<EpubNavigationItem> CreateFullTestEpubNavigation()
        {
            return
            [
                new EpubNavigationItem
                (
                    type: EpubNavigationItemType.LINK,
                    title: "Chapter 1",
                    link: new EpubNavigationItemLink(CHAPTER1_FILE_NAME, CONTENT_DIRECTORY_PATH),
                    contentFile: TestEpubContent.Chapter1File,
                    nestedItems: []
                ),
                new EpubNavigationItem
                (
                    type: EpubNavigationItemType.LINK,
                    title: "Chapter 2",
                    link: new EpubNavigationItemLink(CHAPTER2_FILE_NAME, CONTENT_DIRECTORY_PATH),
                    contentFile: TestEpubContent.Chapter2File,
                    nestedItems: []
                )
            ];
        }

        public static List<EpubNavigationItem> CreateMinimalTestEpubNavigationWithSvgContentDocument()
        {
            return
            [
                new EpubNavigationItem
                (
                    type: EpubNavigationItemType.LINK,
                    title: "SVG content document",
                    link: new EpubNavigationItemLink(IMAGE_SVG_FILE_NAME, CONTENT_DIRECTORY_PATH),
                    contentFile: TestEpubContent.ImageSvgTextFile,
                    nestedItems: []
                )
            ];
        }
    }
}
