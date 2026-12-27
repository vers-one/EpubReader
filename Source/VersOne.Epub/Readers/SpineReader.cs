using System.Collections.Generic;
using VersOne.Epub.Options;
using VersOne.Epub.Schema;

namespace VersOne.Epub.Internal
{
    internal static class SpineReader
    {
        public static List<EpubLocalTextContentFileRef> GetReadingOrder(
            EpubSchema epubSchema, EpubContentRef epubContentRef, SpineReaderOptions spineReaderOptions)
        {
            List<EpubLocalTextContentFileRef> result = new();
            foreach (EpubSpineItemRef spineItemRef in epubSchema.Package.Spine.Items)
            {
                EpubManifestItem? manifestItem = epubSchema.Package.Manifest.Items.Find(item => item.Id == spineItemRef.IdRef);
                if (manifestItem == null)
                {
                    if (spineReaderOptions.IgnoreMissingManifestItems)
                    {
                        continue;
                    }
                    throw new EpubPackageException($"Incorrect EPUB spine: item with IdRef = \"{spineItemRef.IdRef}\" is missing in the manifest.");
                }
                if (epubContentRef.AllFiles.ContainsRemoteFileRefWithUrl(manifestItem.Href))
                {
                    if (spineReaderOptions.SkipSpineItemsReferencingRemoteContent)
                    {
                        continue;
                    }
                    throw new EpubPackageException($"Incorrect EPUB manifest: EPUB spine item \"{manifestItem.Href}\" cannot be a remote resource.");
                }
                if (!epubContentRef.AllFiles.ContainsLocalFileRefWithKey(manifestItem.Href))
                {
                    if (spineReaderOptions.IgnoreMissingContentFiles)
                    {
                        continue;
                    }
                    throw new EpubPackageException($"Incorrect EPUB manifest: content file with href = \"{manifestItem.Href}\" is missing in the book.");
                }
                EpubLocalContentFileRef localContentFileRef = epubContentRef.AllFiles.GetLocalFileRefByKey(manifestItem.Href);
                if (!EpubContentTypeUtils.IsContentDocumentType(localContentFileRef.ContentType))
                {
                    if (spineReaderOptions.IgnoreContentFileIsNotContentDocumentError)
                    {
                        continue;
                    }
                    throw new EpubPackageException($"Incorrect EPUB manifest: content file with href = \"{manifestItem.Href}\" is not an EPUB content document.");
                }
                EpubLocalTextContentFileRef contentDocumentFileRef = localContentFileRef is EpubLocalTextContentFileRef textContentFileRef
                    ? textContentFileRef
                    : ((EpubLocalByteContentFileRef)localContentFileRef).AsEpubLocalTextContentFileRef();
                result.Add(contentDocumentFileRef);
            }
            return result;
        }
    }
}
