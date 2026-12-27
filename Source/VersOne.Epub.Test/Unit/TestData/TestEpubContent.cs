using static VersOne.Epub.Test.Unit.TestData.TestEpubData;

namespace VersOne.Epub.Test.Unit.TestData
{
    internal static class TestEpubContent
    {
        public static EpubContent CreateMinimalTestEpubContentWithNavigation()
        {
            List<EpubLocalTextContentFile> htmlLocal =
            [
                MinimalNavFile
            ];
            List<EpubLocalContentFile> allFilesLocal =
            [
                MinimalNavFile
            ];
            return new EpubContent
            (
                cover: null,
                navigationHtmlFile: MinimalNavFile,
                html: new EpubContentCollection<EpubLocalTextContentFile, EpubRemoteTextContentFile>(htmlLocal.AsReadOnly()),
                css: new EpubContentCollection<EpubLocalTextContentFile, EpubRemoteTextContentFile>(),
                images: new EpubContentCollection<EpubLocalByteContentFile, EpubRemoteByteContentFile>(),
                fonts: new EpubContentCollection<EpubLocalByteContentFile, EpubRemoteByteContentFile>(),
                audio: new EpubContentCollection<EpubLocalByteContentFile, EpubRemoteByteContentFile>(),
                allFiles: new EpubContentCollection<EpubLocalContentFile, EpubRemoteContentFile>(allFilesLocal.AsReadOnly())
            );
        }

        public static EpubContent CreateFullTestEpubContent(bool populateRemoteFilesContents)
        {
            List<EpubLocalTextContentFile> htmlLocal =
            [
                Chapter1File,
                Chapter2File,
                FullNavFile
            ];
            List<EpubRemoteTextContentFile> htmlRemote =
            [
                populateRemoteFilesContents ? RemoteHtmlContentFile : RemoteHtmlContentFileWithNoContent
            ];
            List<EpubLocalTextContentFile> cssLocal =
            [
                Styles1File,
                Styles2File
            ];
            List<EpubRemoteTextContentFile> cssRemote =
            [
                populateRemoteFilesContents ? RemoteCssContentFile : RemoteCssContentFileWithNoContent
            ];
            List<EpubLocalByteContentFile> imagesLocal =
            [
                ImageJpeg1File,
                ImageJpeg2File,
                CoverFile
            ];
            List<EpubRemoteByteContentFile> imagesRemote =
            [
                populateRemoteFilesContents ? RemoteImageContentFile : RemoteImageContentFileWithNoContent
            ];
            List<EpubLocalByteContentFile> fontsLocal =
            [
                Font1File,
                Font2File
            ];
            List<EpubRemoteByteContentFile> fontsRemote =
            [
                populateRemoteFilesContents ? RemoteFontContentFile : RemoteFontContentFileWithNoContent
            ];
            List<EpubLocalByteContentFile> audioLocal =
            [
                Audio1File,
                Audio2File
            ];
            List<EpubRemoteByteContentFile> audioRemote =
            [
                populateRemoteFilesContents ? RemoteAudioContentFile : RemoteAudioContentFileWithNoContent
            ];
            List<EpubLocalContentFile> allFilesLocal =
            [
                Chapter1File,
                Chapter2File,
                FullNavFile,
                Styles1File,
                Styles2File,
                ImageJpeg1File,
                ImageJpeg2File,
                CoverFile,
                Font1File,
                Font2File,
                Audio1File,
                Audio2File,
                VideoFile,
                NcxFile
            ];
            List<EpubRemoteContentFile> allFilesRemote =
            [
                populateRemoteFilesContents ? RemoteHtmlContentFile : RemoteHtmlContentFileWithNoContent,
                populateRemoteFilesContents? RemoteCssContentFile : RemoteCssContentFileWithNoContent,
                populateRemoteFilesContents? RemoteImageContentFile : RemoteImageContentFileWithNoContent,
                populateRemoteFilesContents? RemoteFontContentFile : RemoteFontContentFileWithNoContent,
                populateRemoteFilesContents? RemoteAudioContentFile : RemoteAudioContentFileWithNoContent,
                populateRemoteFilesContents? RemoteXmlContentFile : RemoteXmlContentFileWithNoContent,
                populateRemoteFilesContents? RemoteVideoContentFile : RemoteVideoContentFileWithNoContent
            ];
            return new
            (
                cover: CoverFile,
                navigationHtmlFile: FullNavFile,
                html: new EpubContentCollection<EpubLocalTextContentFile, EpubRemoteTextContentFile>(htmlLocal.AsReadOnly(), htmlRemote.AsReadOnly()),
                css: new EpubContentCollection<EpubLocalTextContentFile, EpubRemoteTextContentFile>(cssLocal.AsReadOnly(), cssRemote.AsReadOnly()),
                images: new EpubContentCollection<EpubLocalByteContentFile, EpubRemoteByteContentFile>(imagesLocal.AsReadOnly(), imagesRemote.AsReadOnly()),
                fonts: new EpubContentCollection<EpubLocalByteContentFile, EpubRemoteByteContentFile>(fontsLocal.AsReadOnly(), fontsRemote.AsReadOnly()),
                audio: new EpubContentCollection<EpubLocalByteContentFile, EpubRemoteByteContentFile>(audioLocal.AsReadOnly(), audioRemote.AsReadOnly()),
                allFiles: new EpubContentCollection<EpubLocalContentFile, EpubRemoteContentFile>(allFilesLocal.AsReadOnly(), allFilesRemote.AsReadOnly())
            );
        }

        public static EpubContent CreateMinimalTestEpubContentWithSvgContentDocument()
        {
            List<EpubLocalTextContentFile> htmlLocal =
            [
                MinimalNavFileWithSvgContentDocument
            ];
            List<EpubLocalByteContentFile> imagesLocal =
            [
                ImageSvgByteFile
            ];
            List<EpubLocalContentFile> allFilesLocal =
            [
                MinimalNavFileWithSvgContentDocument,
                ImageSvgByteFile
            ];
            return new EpubContent
            (
                cover: null,
                navigationHtmlFile: MinimalNavFileWithSvgContentDocument,
                html: new EpubContentCollection<EpubLocalTextContentFile, EpubRemoteTextContentFile>(htmlLocal.AsReadOnly()),
                css: new EpubContentCollection<EpubLocalTextContentFile, EpubRemoteTextContentFile>(),
                images: new EpubContentCollection<EpubLocalByteContentFile, EpubRemoteByteContentFile>(imagesLocal.AsReadOnly()),
                fonts: new EpubContentCollection<EpubLocalByteContentFile, EpubRemoteByteContentFile>(),
                audio: new EpubContentCollection<EpubLocalByteContentFile, EpubRemoteByteContentFile>(),
                allFiles: new EpubContentCollection<EpubLocalContentFile, EpubRemoteContentFile>(allFilesLocal.AsReadOnly())
            );
        }

        public static EpubLocalTextContentFile Chapter1File =>
            new
            (
                key: CHAPTER1_FILE_NAME,
                contentType: HTML_CONTENT_TYPE,
                contentMimeType: HTML_CONTENT_MIME_TYPE,
                filePath: CHAPTER1_FILE_PATH,
                content: TestEpubFiles.CHAPTER1_FILE_CONTENT
            );

        public static EpubLocalTextContentFile Chapter2File =>
            new
            (
                key: CHAPTER2_FILE_NAME,
                contentType: HTML_CONTENT_TYPE,
                contentMimeType: HTML_CONTENT_MIME_TYPE,
                filePath: CHAPTER2_FILE_PATH,
                content: TestEpubFiles.CHAPTER2_FILE_CONTENT
            );

        public static EpubLocalTextContentFile Styles1File =>
            new
            (
                key: STYLES1_FILE_NAME,
                contentType: CSS_CONTENT_TYPE,
                contentMimeType: CSS_CONTENT_MIME_TYPE,
                filePath: STYLES1_FILE_PATH,
                content: TestEpubFiles.STYLES1_FILE_CONTENT
            );

        public static EpubLocalTextContentFile Styles2File =>
            new
            (
                key: STYLES2_FILE_NAME,
                contentType: CSS_CONTENT_TYPE,
                contentMimeType: CSS_CONTENT_MIME_TYPE,
                filePath: STYLES2_FILE_PATH,
                content: TestEpubFiles.STYLES2_FILE_CONTENT
            );

        public static EpubLocalByteContentFile ImageJpeg1File =>
            new
            (
                key: IMAGE_JPEG1_FILE_NAME,
                contentType: IMAGE_JPEG_CONTENT_TYPE,
                contentMimeType: IMAGE_JPEG_CONTENT_MIME_TYPE,
                filePath: IMAGE_JPEG1_FILE_PATH,
                content: TestEpubFiles.IMAGE_JPEG1_FILE_CONTENT
            );

        public static EpubLocalByteContentFile ImageJpeg2File =>
            new
            (
                key: IMAGE_JPEG2_FILE_NAME,
                contentType: IMAGE_JPEG_CONTENT_TYPE,
                contentMimeType: IMAGE_JPEG_CONTENT_MIME_TYPE,
                filePath: IMAGE_JPEG2_FILE_PATH,
                content: TestEpubFiles.IMAGE_JPEG2_FILE_CONTENT
            );

        public static EpubLocalTextContentFile ImageSvgTextFile =>
            new
            (
                key: IMAGE_SVG_FILE_NAME,
                contentType: IMAGE_SVG_CONTENT_TYPE,
                contentMimeType: IMAGE_SVG_CONTENT_MIME_TYPE,
                filePath: IMAGE_SVG_FILE_PATH,
                content: TestEpubFiles.IMAGE_SVG_TEXT_FILE_CONTENT
            );

        public static EpubLocalByteContentFile ImageSvgByteFile =>
            new
            (
                key: IMAGE_SVG_FILE_NAME,
                contentType: IMAGE_SVG_CONTENT_TYPE,
                contentMimeType: IMAGE_SVG_CONTENT_MIME_TYPE,
                filePath: IMAGE_SVG_FILE_PATH,
                content: TestEpubFiles.IMAGE_SVG_BYTE_FILE_CONTENT
            );

        public static EpubLocalByteContentFile Font1File =>
            new
            (
                key: FONT1_FILE_NAME,
                contentType: FONT_CONTENT_TYPE,
                contentMimeType: FONT_CONTENT_MIME_TYPE,
                filePath: FONT1_FILE_PATH,
                content: TestEpubFiles.FONT1_FILE_CONTENT
            );

        public static EpubLocalByteContentFile Font2File =>
            new
            (
                key: FONT2_FILE_NAME,
                contentType: FONT_CONTENT_TYPE,
                contentMimeType: FONT_CONTENT_MIME_TYPE,
                filePath: FONT2_FILE_PATH,
                content: TestEpubFiles.FONT2_FILE_CONTENT
            );

        public static EpubLocalByteContentFile Audio1File =>
            new
            (
                key: AUDIO1_FILE_NAME,
                contentType: AUDIO_CONTENT_TYPE,
                contentMimeType: AUDIO_MPEG_CONTENT_MIME_TYPE,
                filePath: AUDIO1_FILE_PATH,
                content: TestEpubFiles.AUDIO_FILE_CONTENT
            );

        public static EpubLocalByteContentFile Audio2File =>
            new
            (
                key: AUDIO2_FILE_NAME,
                contentType: AUDIO_CONTENT_TYPE,
                contentMimeType: AUDIO_MPEG_CONTENT_MIME_TYPE,
                filePath: AUDIO2_FILE_PATH,
                content: TestEpubFiles.AUDIO_FILE_CONTENT
            );

        public static EpubLocalByteContentFile VideoFile =>
            new
            (
                key: VIDEO_FILE_NAME,
                contentType: OTHER_CONTENT_TYPE,
                contentMimeType: VIDEO_MP4_CONTENT_MIME_TYPE,
                filePath: VIDEO_FILE_PATH,
                content: TestEpubFiles.VIDEO_FILE_CONTENT
            );

        public static EpubRemoteTextContentFile RemoteHtmlContentFile =>
            new
            (
                key: REMOTE_HTML_CONTENT_FILE_HREF,
                contentType: HTML_CONTENT_TYPE,
                contentMimeType: HTML_CONTENT_MIME_TYPE,
                content: TestEpubFiles.REMOTE_HTML_FILE_CONTENT
            );

        public static EpubRemoteTextContentFile RemoteHtmlContentFileWithNoContent =>
            new
            (
                key: REMOTE_HTML_CONTENT_FILE_HREF,
                contentType: HTML_CONTENT_TYPE,
                contentMimeType: HTML_CONTENT_MIME_TYPE,
                content: null
            );

        public static EpubRemoteTextContentFile RemoteCssContentFile =>
            new
            (
                key: REMOTE_CSS_CONTENT_FILE_HREF,
                contentType: CSS_CONTENT_TYPE,
                contentMimeType: CSS_CONTENT_MIME_TYPE,
                content: TestEpubFiles.REMOTE_CSS_FILE_CONTENT
            );

        public static EpubRemoteTextContentFile RemoteCssContentFileWithNoContent =>
            new
            (
                key: REMOTE_CSS_CONTENT_FILE_HREF,
                contentType: CSS_CONTENT_TYPE,
                contentMimeType: CSS_CONTENT_MIME_TYPE,
                content: null
            );

        public static EpubRemoteByteContentFile RemoteImageContentFile =>
            new
            (
                key: REMOTE_IMAGE_CONTENT_FILE_HREF,
                contentType: IMAGE_JPEG_CONTENT_TYPE,
                contentMimeType: IMAGE_JPEG_CONTENT_MIME_TYPE,
                content: TestEpubFiles.REMOTE_IMAGE_FILE_CONTENT
            );

        public static EpubRemoteByteContentFile RemoteImageContentFileWithNoContent =>
            new
            (
                key: REMOTE_IMAGE_CONTENT_FILE_HREF,
                contentType: IMAGE_JPEG_CONTENT_TYPE,
                contentMimeType: IMAGE_JPEG_CONTENT_MIME_TYPE,
                content: null
            );

        public static EpubRemoteByteContentFile RemoteFontContentFile =>
            new
            (
                key: REMOTE_FONT_CONTENT_FILE_HREF,
                contentType: FONT_CONTENT_TYPE,
                contentMimeType: FONT_CONTENT_MIME_TYPE,
                content: TestEpubFiles.REMOTE_FONT_FILE_CONTENT
            );

        public static EpubRemoteByteContentFile RemoteFontContentFileWithNoContent =>
            new
            (
                key: REMOTE_FONT_CONTENT_FILE_HREF,
                contentType: FONT_CONTENT_TYPE,
                contentMimeType: FONT_CONTENT_MIME_TYPE,
                content: null
            );

        public static EpubRemoteTextContentFile RemoteXmlContentFile =>
            new
            (
                key: REMOTE_XML_CONTENT_FILE_HREF,
                contentType: XML_CONTENT_TYPE,
                contentMimeType: XML_CONTENT_MIME_TYPE,
                content: TestEpubFiles.REMOTE_XML_FILE_CONTENT
            );

        public static EpubRemoteTextContentFile RemoteXmlContentFileWithNoContent =>
            new
            (
                key: REMOTE_XML_CONTENT_FILE_HREF,
                contentType: XML_CONTENT_TYPE,
                contentMimeType: XML_CONTENT_MIME_TYPE,
                content: null
            );

        public static EpubRemoteByteContentFile RemoteAudioContentFile =>
            new
            (
                key: REMOTE_AUDIO_CONTENT_FILE_HREF,
                contentType: AUDIO_CONTENT_TYPE,
                contentMimeType: AUDIO_MPEG_CONTENT_MIME_TYPE,
                content: TestEpubFiles.REMOTE_AUDIO_FILE_CONTENT
            );

        public static EpubRemoteByteContentFile RemoteAudioContentFileWithNoContent =>
            new
            (
                key: REMOTE_AUDIO_CONTENT_FILE_HREF,
                contentType: AUDIO_CONTENT_TYPE,
                contentMimeType: AUDIO_MPEG_CONTENT_MIME_TYPE,
                content: null
            );

        public static EpubRemoteByteContentFile RemoteVideoContentFile =>
            new
            (
                key: REMOTE_VIDEO_CONTENT_FILE_HREF,
                contentType: OTHER_CONTENT_TYPE,
                contentMimeType: VIDEO_MP4_CONTENT_MIME_TYPE,
                content: TestEpubFiles.REMOTE_VIDEO_FILE_CONTENT
            );

        public static EpubRemoteByteContentFile RemoteVideoContentFileWithNoContent =>
            new
            (
                key: REMOTE_VIDEO_CONTENT_FILE_HREF,
                contentType: OTHER_CONTENT_TYPE,
                contentMimeType: VIDEO_MP4_CONTENT_MIME_TYPE,
                content: null
            );

        public static EpubLocalTextContentFile MinimalNavFile =>
            new
            (
                key: NAV_FILE_NAME,
                contentType: HTML_CONTENT_TYPE,
                contentMimeType: HTML_CONTENT_MIME_TYPE,
                filePath: NAV_FILE_PATH,
                content: TestEpubFiles.MINIMAL_NAV_FILE_CONTENT
            );

        public static EpubLocalTextContentFile FullNavFile =>
            new
            (
                key: NAV_FILE_NAME,
                contentType: HTML_CONTENT_TYPE,
                contentMimeType: HTML_CONTENT_MIME_TYPE,
                filePath: NAV_FILE_PATH,
                content: TestEpubFiles.FULL_NAV_FILE_CONTENT
            );

        public static EpubLocalTextContentFile MinimalNavFileWithSvgContentDocument =>
            new
            (
                key: NAV_FILE_NAME,
                contentType: HTML_CONTENT_TYPE,
                contentMimeType: HTML_CONTENT_MIME_TYPE,
                filePath: NAV_FILE_PATH,
                content: TestEpubFiles.NAV_FILE_WITH_SVG_CONTENT_DOCUMENT_CONTENT
            );

        public static EpubLocalByteContentFile CoverFile =>
            new
            (
                key: COVER_FILE_NAME,
                contentType: IMAGE_JPEG_CONTENT_TYPE,
                contentMimeType: IMAGE_JPEG_CONTENT_MIME_TYPE,
                filePath: COVER_FILE_PATH,
                content: TestEpubFiles.COVER_FILE_CONTENT
            );

        public static EpubLocalTextContentFile NcxFile =>
            new
            (
                key: NCX_FILE_NAME,
                contentType: NCX_CONTENT_TYPE,
                contentMimeType: NCX_CONTENT_MIME_TYPE,
                filePath: NCX_FILE_PATH,
                content: TestEpubFiles.NCX_FILE_CONTENT
            );
    }
}
