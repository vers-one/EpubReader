using VersOne.Epub.Internal;
using VersOne.Epub.Options;
using VersOne.Epub.Schema;
using VersOne.Epub.Test.Comparers;
using VersOne.Epub.Test.Unit.Mocks;
using VersOne.Epub.Test.Unit.TestData;

namespace VersOne.Epub.Test.Unit.Readers
{
    public class SpineReaderTests
    {
        private static EpubSchema MinimalEpubSchema =>
            CreateEpubSchema
            (
                manifest: new
                (
                    items:
                    [
                        new
                        (
                            id: "item-1",
                            href: TestEpubData.CHAPTER1_FILE_NAME,
                            mediaType: TestEpubData.HTML_CONTENT_MIME_TYPE
                        )
                    ]
                ),
                spine: new
                (
                    items:
                    [
                        new
                        (
                            idRef: "item-1"
                        )
                    ]
                )
            );

        private static EpubSchema EpubSchemaWithMissingManifestItem =>
            CreateEpubSchema
            (
                manifest: new
                (
                    items:
                    [
                        new
                        (
                            id: "item-2",
                            href: TestEpubData.CHAPTER2_FILE_NAME,
                            mediaType: TestEpubData.HTML_CONTENT_MIME_TYPE
                        )
                    ]
                ),
                spine: new
                (
                    items:
                    [
                        new
                        (
                            idRef: "item-1"
                        )
                    ]
                )
            );

        private static EpubSchema EpubSchemaWithRemoteFile =>
            CreateEpubSchema
            (
                manifest: new
                (
                    items:
                    [
                        new
                        (
                            id: "item-1",
                            href: TestEpubData.REMOTE_HTML_CONTENT_FILE_HREF,
                            mediaType: TestEpubData.HTML_CONTENT_MIME_TYPE
                        )
                    ]
                ),
                spine: new
                (
                    items:
                    [
                        new
                        (
                            idRef: "item-1"
                        )
                    ]
                )
            );

        [Fact(DisplayName = "Getting reading order for a minimal EPUB spine should succeed")]
        public void GetReadingOrderForMinimalSpineTest()
        {
            EpubSchema epubSchema = CreateEpubSchema();
            EpubContentRef epubContentRef = new();
            List<EpubLocalTextContentFileRef> expectedReadingOrder = [];
            List<EpubLocalTextContentFileRef> actualReadingOrder = SpineReader.GetReadingOrder(epubSchema, epubContentRef, new SpineReaderOptions());
            Assert.Equal(expectedReadingOrder, actualReadingOrder);
        }

        [Fact(DisplayName = "Getting reading order for a typical EPUB spine should succeed")]
        public void GetReadingOrderForTypicalSpineTest()
        {
            EpubSchema epubSchema = CreateEpubSchema
            (
                manifest: new
                (
                    items:
                    [
                        new
                        (
                            id: "item-1",
                            href: TestEpubData.CHAPTER1_FILE_NAME,
                            mediaType: TestEpubData.HTML_CONTENT_MIME_TYPE
                        ),
                        new
                        (
                            id: "item-2",
                            href: TestEpubData.CHAPTER2_FILE_NAME,
                            mediaType: TestEpubData.HTML_CONTENT_MIME_TYPE
                        )
                    ]
                ),
                spine: new EpubSpine
                (
                    items:
                    [
                        new
                        (
                            idRef: "item-1"
                        ),
                        new
                        (
                            idRef: "item-2"
                        )
                    ]
                )
            );
            EpubLocalTextContentFileRef htmlFileRef1 = CreateTestHtmlFileRef(TestEpubData.CHAPTER1_FILE_NAME);
            EpubLocalTextContentFileRef htmlFileRef2 = CreateTestHtmlFileRef(TestEpubData.CHAPTER2_FILE_NAME);
            List<EpubLocalTextContentFileRef> htmlLocal =
            [
                htmlFileRef1,
                htmlFileRef2
            ];
            List<EpubLocalContentFileRef> allFilesLocal =
            [
                htmlFileRef1,
                htmlFileRef2
            ];
            EpubContentRef epubContentRef = new
            (
                html: new EpubContentCollectionRef<EpubLocalTextContentFileRef, EpubRemoteTextContentFileRef>(htmlLocal.AsReadOnly()),
                allFiles: new EpubContentCollectionRef<EpubLocalContentFileRef, EpubRemoteContentFileRef>(allFilesLocal.AsReadOnly())
            );
            List<EpubLocalTextContentFileRef> expectedReadingOrder =
            [
                htmlFileRef1,
                htmlFileRef2
            ];
            List<EpubLocalTextContentFileRef> actualReadingOrder = SpineReader.GetReadingOrder(epubSchema, epubContentRef, new SpineReaderOptions());
            Assert.Equal(expectedReadingOrder, actualReadingOrder);
        }

        [Fact(DisplayName = "Getting reading order for a spine with an SVG content document should succeed")]
        public void GetReadingOrderForSpineWithSvgContentDocumentTest()
        {
            EpubSchema epubSchema = CreateEpubSchema
            (
                manifest: new
                (
                    items:
                    [
                        new
                        (
                            id: "item-1",
                            href: TestEpubData.CHAPTER1_FILE_NAME,
                            mediaType: TestEpubData.HTML_CONTENT_MIME_TYPE
                        ),
                        new
                        (
                            id: "item-2",
                            href: TestEpubData.IMAGE_SVG_FILE_NAME,
                            mediaType: TestEpubData.IMAGE_SVG_CONTENT_MIME_TYPE
                        )
                    ]
                ),
                spine: new
                (
                    items:
                    [
                        new
                        (
                            idRef: "item-1"
                        ),
                        new
                        (
                            idRef: "item-2"
                        )
                    ]
                )
            );
            EpubLocalTextContentFileRef htmlFileRef = CreateTestHtmlFileRef(TestEpubData.CHAPTER1_FILE_NAME);
            EpubLocalByteContentFileRef svgByteFileRef = CreateTestByteFileRef(TestEpubData.IMAGE_SVG_FILE_NAME, EpubContentType.IMAGE_SVG,
                TestEpubData.IMAGE_SVG_CONTENT_MIME_TYPE, TestEpubFiles.IMAGE_SVG_TEXT_FILE_CONTENT);
            List<EpubLocalTextContentFileRef> htmlLocal =
            [
                htmlFileRef
            ];
            List<EpubLocalByteContentFileRef> imagesLocal =
            [
                svgByteFileRef
            ];
            List<EpubLocalContentFileRef> allFilesLocal =
            [
                htmlFileRef,
                svgByteFileRef
            ];
            EpubContentRef epubContentRef = new
            (
                html: new EpubContentCollectionRef<EpubLocalTextContentFileRef, EpubRemoteTextContentFileRef>(htmlLocal.AsReadOnly()),
                images: new EpubContentCollectionRef<EpubLocalByteContentFileRef, EpubRemoteByteContentFileRef>(imagesLocal.AsReadOnly()),
                allFiles: new EpubContentCollectionRef<EpubLocalContentFileRef, EpubRemoteContentFileRef>(allFilesLocal.AsReadOnly())
            );
            List<EpubLocalTextContentFileRef> expectedReadingOrder =
            [
                htmlFileRef,
                CreateTestTextFileRef(TestEpubData.IMAGE_SVG_FILE_NAME, EpubContentType.IMAGE_SVG, TestEpubData.IMAGE_SVG_CONTENT_MIME_TYPE,
                    TestEpubFiles.IMAGE_SVG_TEXT_FILE_CONTENT)
            ];
            List<EpubLocalTextContentFileRef> actualReadingOrder = SpineReader.GetReadingOrder(epubSchema, epubContentRef, new SpineReaderOptions());
            EpubContentRefComparer.CompareEpubLocalTextContentFileRefLists(expectedReadingOrder, actualReadingOrder);
        }

        [Fact(DisplayName = "GetReadingOrder should throw EpubPackageException if there is no manifest item with ID matching to the ID ref of a spine item and no SpineReaderOptions are provided")]
        public void GetReadingOrderWithMissingManifestItemAndDefaultOptionsTest()
        {
            EpubSchema epubSchema = EpubSchemaWithMissingManifestItem;
            EpubContentRef epubContentRef = new();
            Assert.Throws<EpubPackageException>(() => SpineReader.GetReadingOrder(epubSchema, epubContentRef, new SpineReaderOptions()));
        }

        [Fact(DisplayName = "GetReadingOrder should skip non-existent manifest items when IgnoreMissingManifestItems = true")]
        public void GetReadingOrderWithMissingManifestItemAndIgnoreMissingManifestItemsTest()
        {
            EpubSchema epubSchema = EpubSchemaWithMissingManifestItem;
            EpubContentRef epubContentRef = new();
            SpineReaderOptions spineReaderOptions = new()
            {
                IgnoreMissingManifestItems = true
            };
            List<EpubLocalTextContentFileRef> expectedReadingOrder = [];
            List<EpubLocalTextContentFileRef> actualReadingOrder = SpineReader.GetReadingOrder(epubSchema, epubContentRef, spineReaderOptions);
            Assert.Equal(expectedReadingOrder, actualReadingOrder);
        }

        [Fact(DisplayName = "GetReadingOrder should throw EpubPackageException if the content file referenced by a spine item is a remote resource and no SpineReaderOptions are provided")]
        public void GetReadingOrderWithRemoteContentFileAndDefaultOptionsTest()
        {
            EpubSchema epubSchema = EpubSchemaWithRemoteFile;
            EpubContentRef epubContentRef = CreateEpubContentRefForTestRemoteFile(epubSchema.Package.Manifest.Items[0].Href);
            Assert.Throws<EpubPackageException>(() => SpineReader.GetReadingOrder(epubSchema, epubContentRef, new SpineReaderOptions()));
        }

        [Fact(DisplayName = "GetReadingOrder should skip spine items referencing remote content files when SkipSpineItemsReferencingRemoteContent = true")]
        public void GetReadingOrderWithRemoteContentFileAndSkipSpineItemsReferencingRemoteContentTest()
        {
            EpubSchema epubSchema = EpubSchemaWithRemoteFile;
            EpubContentRef epubContentRef = CreateEpubContentRefForTestRemoteFile(epubSchema.Package.Manifest.Items[0].Href);
            SpineReaderOptions spineReaderOptions = new()
            {
                SkipSpineItemsReferencingRemoteContent = true
            };
            List<EpubLocalTextContentFileRef> expectedReadingOrder = [];
            List<EpubLocalTextContentFileRef> actualReadingOrder = SpineReader.GetReadingOrder(epubSchema, epubContentRef, spineReaderOptions);
            Assert.Equal(expectedReadingOrder, actualReadingOrder);
        }

        [Fact(DisplayName = "GetReadingOrder should throw EpubPackageException if there is no content file referenced by a manifest item and no SpineReaderOptions are provided")]
        public void GetReadingOrderWithMissingContentFileAndDefaultOptionsTest()
        {
            EpubSchema epubSchema = MinimalEpubSchema;
            EpubContentRef epubContentRef = new();
            Assert.Throws<EpubPackageException>(() => SpineReader.GetReadingOrder(epubSchema, epubContentRef, new SpineReaderOptions()));
        }

        [Fact(DisplayName = "GetReadingOrder should skip spine items referencing missing content files when IgnoreMissingContentFiles = true")]
        public void GetReadingOrderWithMissingContentFileAndIgnoreMissingContentFilesTest()
        {
            EpubSchema epubSchema = MinimalEpubSchema;
            EpubContentRef epubContentRef = new();
            SpineReaderOptions spineReaderOptions = new()
            {
                IgnoreMissingContentFiles = true
            };
            List<EpubLocalTextContentFileRef> expectedReadingOrder = [];
            List<EpubLocalTextContentFileRef> actualReadingOrder = SpineReader.GetReadingOrder(epubSchema, epubContentRef, spineReaderOptions);
            Assert.Equal(expectedReadingOrder, actualReadingOrder);
        }

        [Fact(DisplayName = "GetReadingOrder should throw EpubPackageException if a spine item references a content file that is not an EPUB content document and no SpineReaderOptions are provided")]
        public void GetReadingOrderWithNonContentDocumentFileAndDefaultOptionsTest()
        {
            EpubSchema epubSchema = CreateEpubSchema
            (
                manifest: new
                (
                    items:
                    [
                        new
                        (
                            id: "item-1",
                            href: TestEpubData.IMAGE_JPEG1_FILE_NAME,
                            mediaType: TestEpubData.IMAGE_JPEG_CONTENT_MIME_TYPE
                        )
                    ]
                ),
                spine: new
                (
                    items:
                    [
                        new
                        (
                            idRef: "item-1"
                        )
                    ]
                )
            );
            EpubLocalByteContentFileRef imageFileRef = CreateTestByteFileRef(TestEpubData.IMAGE_JPEG1_FILE_NAME, EpubContentType.IMAGE_JPEG,
                TestEpubData.IMAGE_JPEG_CONTENT_MIME_TYPE);
            List<EpubLocalByteContentFileRef> imagesLocal =
            [
                imageFileRef
            ];
            List<EpubLocalContentFileRef> allFilesLocal =
            [
                imageFileRef
            ];
            EpubContentRef epubContentRef = new
            (
                images: new EpubContentCollectionRef<EpubLocalByteContentFileRef, EpubRemoteByteContentFileRef>(imagesLocal.AsReadOnly()),
                allFiles: new EpubContentCollectionRef<EpubLocalContentFileRef, EpubRemoteContentFileRef>(allFilesLocal.AsReadOnly())
            );
            Assert.Throws<EpubPackageException>(() => SpineReader.GetReadingOrder(epubSchema, epubContentRef, new SpineReaderOptions()));
        }

        [Fact(DisplayName = "GetReadingOrder should skip spine items referencing files that are not content documents when IgnoreContentFileIsNotContentDocumentError = true")]
        public void GetReadingOrderWithNonContentDocumentFileAndIgnoreContentFileIsNotContentDocumentErrorTest()
        {
            EpubSchema epubSchema = CreateEpubSchema
            (
                manifest: new
                (
                    items:
                    [
                        new
                        (
                            id: "item-1",
                            href: TestEpubData.IMAGE_JPEG1_FILE_NAME,
                            mediaType: TestEpubData.IMAGE_JPEG_CONTENT_MIME_TYPE
                        )
                    ]
                ),
                spine: new
                (
                    items:
                    [
                        new
                        (
                            idRef: "item-1"
                        )
                    ]
                )
            );
            EpubLocalByteContentFileRef imageFileRef = CreateTestByteFileRef(TestEpubData.IMAGE_JPEG1_FILE_NAME, EpubContentType.IMAGE_JPEG,
                TestEpubData.IMAGE_JPEG_CONTENT_MIME_TYPE);
            List<EpubLocalByteContentFileRef> imagesLocal =
            [
                imageFileRef
            ];
            List<EpubLocalContentFileRef> allFilesLocal =
            [
                imageFileRef
            ];
            EpubContentRef epubContentRef = new
            (
                images: new EpubContentCollectionRef<EpubLocalByteContentFileRef, EpubRemoteByteContentFileRef>(imagesLocal.AsReadOnly()),
                allFiles: new EpubContentCollectionRef<EpubLocalContentFileRef, EpubRemoteContentFileRef>(allFilesLocal.AsReadOnly())
            );
            SpineReaderOptions spineReaderOptions = new()
            {
                IgnoreContentFileIsNotContentDocumentError = true
            };
            List<EpubLocalTextContentFileRef> expectedReadingOrder = [];
            List<EpubLocalTextContentFileRef> actualReadingOrder = SpineReader.GetReadingOrder(epubSchema, epubContentRef, spineReaderOptions);
            EpubContentRefComparer.CompareEpubLocalTextContentFileRefLists(expectedReadingOrder, actualReadingOrder);
        }

        private static EpubSchema CreateEpubSchema(EpubManifest? manifest = null, EpubSpine? spine = null)
        {
            return new
            (
                package: new
                (
                    uniqueIdentifier: null,
                    epubVersion: EpubVersion.EPUB_3,
                    metadata: new(),
                    manifest: manifest ?? new(),
                    spine: spine ?? new(),
                    guide: null
                ),
                epub2Ncx: null,
                epub3NavDocument: null,
                mediaOverlays: null,
                contentDirectoryPath: String.Empty
            );
        }

        private static EpubLocalTextContentFileRef CreateTestHtmlFileRef(string fileName)
        {
            return CreateTestTextFileRef(fileName, EpubContentType.XHTML_1_1, TestEpubData.HTML_CONTENT_MIME_TYPE);
        }

        private static EpubLocalTextContentFileRef CreateTestTextFileRef(string fileName, EpubContentType contentType, string contentMimeType,
            string? content = null)
        {
            return new(new EpubContentFileRefMetadata(fileName, contentType, contentMimeType), fileName, new TestZipFileEntry(content),
                new TestEpubContentLoader(content));
        }

        private static EpubLocalByteContentFileRef CreateTestByteFileRef(string fileName, EpubContentType contentType, string contentMimeType,
            string? content = null)
        {
            return new(new EpubContentFileRefMetadata(fileName, contentType, contentMimeType), fileName, new TestZipFileEntry(content),
                new TestEpubContentLoader(content));
        }

        private static EpubContentRef CreateEpubContentRefForTestRemoteFile(string fileUrl)
        {
            EpubRemoteTextContentFileRef remoteTextFileRef = new
            (
                metadata: new
                (
                    key: fileUrl,
                    contentType: EpubContentType.XHTML_1_1,
                    contentMimeType: TestEpubData.HTML_CONTENT_MIME_TYPE
                ),
                epubContentLoader: new TestEpubContentLoader()
            );
            List<EpubRemoteTextContentFileRef> htmlRemote =
            [
                remoteTextFileRef
            ];
            List<EpubRemoteContentFileRef> allFilesRemote =
            [
                remoteTextFileRef
            ];
            EpubContentRef epubContentRef = new
            (
                html: new EpubContentCollectionRef<EpubLocalTextContentFileRef, EpubRemoteTextContentFileRef>(null, htmlRemote.AsReadOnly()),
                allFiles: new EpubContentCollectionRef<EpubLocalContentFileRef, EpubRemoteContentFileRef>(null, allFilesRemote.AsReadOnly())
            );
            return epubContentRef;
        }
    }
}
