using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using VersOne.Epub.Environment;
using VersOne.Epub.Options;
using VersOne.Epub.Utils;

namespace VersOne.Epub.Internal
{
    internal class BookReader
    {
        private readonly IEnvironmentDependencies environmentDependencies;
        private readonly EpubReaderOptions epubReaderOptions;

        public BookReader(IEnvironmentDependencies environmentDependencies, EpubReaderOptions? epubReaderOptions = null)
        {
            this.environmentDependencies = environmentDependencies ?? throw new ArgumentNullException(nameof(environmentDependencies));
            this.epubReaderOptions = epubReaderOptions ?? new EpubReaderOptions();
        }

        public EpubBook? ReadBook(string filePath)
        {
            return ReadBookAsync(filePath).ExecuteAndUnwrapAggregateException();
        }

        public EpubBook? ReadBook(Stream stream)
        {
            return ReadBookAsync(stream).ExecuteAndUnwrapAggregateException();
        }

        public async Task<EpubBook?> ReadBookAsync(string filePath)
        {
            BookRefReader bookRefReader = new(environmentDependencies, epubReaderOptions);
            EpubBookRef? epubBookRef = await bookRefReader.OpenBookAsync(filePath).ConfigureAwait(false);
            return epubBookRef != null ? await ReadBookAsync(epubBookRef).ConfigureAwait(false) : null;
        }

        public async Task<EpubBook?> ReadBookAsync(Stream stream)
        {
            BookRefReader bookRefReader = new(environmentDependencies, epubReaderOptions);
            EpubBookRef? epubBookRef = await bookRefReader.OpenBookAsync(stream).ConfigureAwait(false);
            return epubBookRef != null ? await ReadBookAsync(epubBookRef).ConfigureAwait(false) : null;
        }

        private static async Task<List<EpubLocalTextContentFile>> ReadReadingOrderAsync(
            EpubContent epubContent, List<EpubLocalTextContentFileRef> contentDocumentFileRefs)
        {
            List<EpubLocalTextContentFile> result = new();
            foreach (EpubLocalTextContentFileRef contentDocumentFileRef in contentDocumentFileRefs)
            {
                EpubLocalContentFile localContentFile = epubContent.AllFiles.GetLocalFileByKey(contentDocumentFileRef.Key);
                if (localContentFile is EpubLocalTextContentFile textContentFile)
                {
                    result.Add(textContentFile);
                }
                else
                {
                    result.Add(await ReadLocalTextContentFile(contentDocumentFileRef).ConfigureAwait(false));
                }
            }
            return result;
        }

        private static async Task<List<EpubNavigationItem>> ReadNavigationAsync(EpubContent epubContent, List<EpubNavigationItemRef> navigationItemRefs)
        {
            List<EpubNavigationItem> result = new();
            foreach (EpubNavigationItemRef navigationItemRef in navigationItemRefs)
            {
                EpubNavigationItemType type = navigationItemRef.Type;
                string title = navigationItemRef.Title;
                EpubNavigationItemLink? link = navigationItemRef.Link;
                EpubLocalTextContentFile? contentFile = null;
                if (navigationItemRef.ContentFileRef != null)
                {
                    EpubLocalContentFile localContentFile = epubContent.AllFiles.GetLocalFileByKey(navigationItemRef.ContentFileRef.Key);
                    if (localContentFile is EpubLocalTextContentFile textContentFile)
                    {
                        contentFile = textContentFile;
                    }
                    else
                    {
                        contentFile = await ReadLocalTextContentFile(navigationItemRef.ContentFileRef).ConfigureAwait(false);
                    }
                }
                List<EpubNavigationItem> nestedItems = await ReadNavigationAsync(epubContent, navigationItemRef.NestedItems).ConfigureAwait(false);
                result.Add(new EpubNavigationItem(type, title, link, contentFile, nestedItems));
            }
            return result;
        }

        private static async Task<EpubLocalTextContentFile> ReadLocalTextContentFile(EpubLocalContentFileRef localContentFileRef)
        {
            string key = localContentFileRef.Key;
            EpubContentType contentType = localContentFileRef.ContentType;
            string contentMimeType = localContentFileRef.ContentMimeType;
            string filePath = localContentFileRef.FilePath;
            string content = await localContentFileRef.ReadContentAsTextAsync().ConfigureAwait(false);
            return new(key, contentType, contentMimeType, filePath, content);
        }

        private static async Task<EpubLocalByteContentFile> ReadLocalByteContentFile(EpubLocalContentFileRef localContentFileRef)
        {
            string key = localContentFileRef.Key;
            EpubContentType contentType = localContentFileRef.ContentType;
            string contentMimeType = localContentFileRef.ContentMimeType;
            string filePath = localContentFileRef.FilePath;
            byte[] content = await localContentFileRef.ReadContentAsBytesAsync().ConfigureAwait(false);
            return new(key, contentType, contentMimeType, filePath, content);
        }

        private async Task<EpubBook> ReadBookAsync(EpubBookRef epubBookRef)
        {
            using (epubBookRef)
            {
                string? filePath = epubBookRef.FilePath;
                EpubSchema schema = epubBookRef.Schema;
                string title = epubBookRef.Title;
                List<string> authorList = epubBookRef.AuthorList;
                string author = epubBookRef.Author;
                EpubContent content = await ReadContent(epubBookRef.Content).ConfigureAwait(false);
                byte[]? coverImage = await epubBookRef.ReadCoverAsync().ConfigureAwait(false);
                string? description = epubBookRef.Description;
                List<EpubLocalTextContentFileRef> contentDocumentFileRefs = await epubBookRef.GetReadingOrderAsync().ConfigureAwait(false);
                List<EpubLocalTextContentFile> readingOrder = await ReadReadingOrderAsync(content, contentDocumentFileRefs).ConfigureAwait(false);
                List<EpubNavigationItemRef>? navigationItemRefs = await epubBookRef.GetNavigationAsync().ConfigureAwait(false);
                List<EpubNavigationItem>? navigation = navigationItemRefs != null ?
                    await ReadNavigationAsync(content, navigationItemRefs).ConfigureAwait(false) : null;
                return new(filePath, title, author, authorList, description, coverImage, readingOrder, navigation, schema, content);
            }
        }

        private async Task<EpubContent> ReadContent(EpubContentRef contentRef)
        {
            EpubLocalByteContentFile? cover = null;
            EpubLocalTextContentFile? navigationHtmlFile = null;
            EpubContentCollection<EpubLocalTextContentFile, EpubRemoteTextContentFile> html = await ReadTextContentFiles(contentRef.Html).ConfigureAwait(false);
            EpubContentCollection<EpubLocalTextContentFile, EpubRemoteTextContentFile> css = await ReadTextContentFiles(contentRef.Css).ConfigureAwait(false);
            EpubContentCollection<EpubLocalByteContentFile, EpubRemoteByteContentFile> images = await ReadByteContentFiles(contentRef.Images).ConfigureAwait(false);
            EpubContentCollection<EpubLocalByteContentFile, EpubRemoteByteContentFile> fonts = await ReadByteContentFiles(contentRef.Fonts).ConfigureAwait(false);
            EpubContentCollection<EpubLocalByteContentFile, EpubRemoteByteContentFile> audio = await ReadByteContentFiles(contentRef.Audio).ConfigureAwait(false);
            List<EpubLocalContentFile> allFilesLocal = new();
            HashSet<string> allFilesLocalKeys = new();
            List<EpubRemoteContentFile> allFilesRemote = new();
            HashSet<string> allFilesRemoteKeys = new();
            foreach (EpubLocalTextContentFile localTextContentFile in html.Local.Concat(css.Local))
            {
                allFilesLocal.Add(localTextContentFile);
                allFilesLocalKeys.Add(localTextContentFile.Key);
            }
            foreach (EpubRemoteTextContentFile remoteTextContentFile in html.Remote.Concat(css.Remote))
            {
                allFilesRemote.Add(remoteTextContentFile);
                allFilesRemoteKeys.Add(remoteTextContentFile.Key);
            }
            foreach (EpubLocalByteContentFile localByteContentFile in images.Local.Concat(fonts.Local).Concat(audio.Local))
            {
                allFilesLocal.Add(localByteContentFile);
                allFilesLocalKeys.Add(localByteContentFile.Key);
            }
            foreach (EpubRemoteByteContentFile remoteByteContentFile in images.Remote.Concat(fonts.Remote).Concat(audio.Remote))
            {
                allFilesRemote.Add(remoteByteContentFile);
                allFilesRemoteKeys.Add(remoteByteContentFile.Key);
            }
            foreach (EpubLocalContentFileRef localContentFileRef in contentRef.AllFiles.Local)
            {
                if (!allFilesLocalKeys.Contains(localContentFileRef.Key))
                {
                    if (localContentFileRef is EpubLocalTextContentFileRef)
                    {
                        allFilesLocal.Add(await ReadLocalTextContentFile(localContentFileRef).ConfigureAwait(false));
                    }
                    else
                    {
                        allFilesLocal.Add(await ReadLocalByteContentFile(localContentFileRef).ConfigureAwait(false));
                    }
                    allFilesLocalKeys.Add(localContentFileRef.Key);
                }
            }
            foreach (EpubRemoteContentFileRef remoteContentFileRef in contentRef.AllFiles.Remote)
            {
                if (!allFilesRemoteKeys.Contains(remoteContentFileRef.Key))
                {
                    if (remoteContentFileRef is EpubRemoteTextContentFileRef)
                    {
                        allFilesRemote.Add(await DownloadRemoteTextContentFile(remoteContentFileRef).ConfigureAwait(false));
                    }
                    else
                    {
                        allFilesRemote.Add(await DownloadRemoteByteContentFile(remoteContentFileRef).ConfigureAwait(false));
                    }
                    allFilesRemoteKeys.Add(remoteContentFileRef.Key);
                }
            }
            EpubContentCollection<EpubLocalContentFile, EpubRemoteContentFile> allFiles =
                new(allFilesLocal.AsReadOnly(), allFilesRemote.AsReadOnly(), epubReaderOptions.ContentReaderOptions);
            if (contentRef.Cover != null)
            {
                cover = images.GetLocalFileByKey(contentRef.Cover.Key);
            }
            if (contentRef.NavigationHtmlFile != null)
            {
                navigationHtmlFile = html.GetLocalFileByKey(contentRef.NavigationHtmlFile.Key);
            }
            return new(cover, navigationHtmlFile, html, css, images, fonts, audio, allFiles);
        }

        private async Task<EpubContentCollection<EpubLocalTextContentFile, EpubRemoteTextContentFile>> ReadTextContentFiles(
            EpubContentCollectionRef<EpubLocalTextContentFileRef, EpubRemoteTextContentFileRef> textContentFileCollectionRef)
        {
            List<EpubLocalTextContentFile> local = new();
            List<EpubRemoteTextContentFile> remote = new();
            foreach (EpubLocalTextContentFileRef localTextContentFileRef in textContentFileCollectionRef.Local)
            {
                local.Add(await ReadLocalTextContentFile(localTextContentFileRef).ConfigureAwait(false));
            }
            foreach (EpubRemoteTextContentFileRef remoteTextContentFileRef in textContentFileCollectionRef.Remote)
            {
                remote.Add(await DownloadRemoteTextContentFile(remoteTextContentFileRef).ConfigureAwait(false));
            }
            EpubContentCollection<EpubLocalTextContentFile, EpubRemoteTextContentFile> result =
                new(local.AsReadOnly(), remote.AsReadOnly(), epubReaderOptions.ContentReaderOptions);
            return result;
        }

        private async Task<EpubContentCollection<EpubLocalByteContentFile, EpubRemoteByteContentFile>> ReadByteContentFiles(
            EpubContentCollectionRef<EpubLocalByteContentFileRef, EpubRemoteByteContentFileRef> byteContentFileCollectionRef)
        {
            List<EpubLocalByteContentFile> local = new();
            List<EpubRemoteByteContentFile> remote = new();
            foreach (EpubLocalByteContentFileRef localByteContentFileRef in byteContentFileCollectionRef.Local)
            {
                local.Add(await ReadLocalByteContentFile(localByteContentFileRef).ConfigureAwait(false));
            }
            foreach (EpubRemoteByteContentFileRef remoteByteContentFileRef in byteContentFileCollectionRef.Remote)
            {
                remote.Add(await DownloadRemoteByteContentFile(remoteByteContentFileRef).ConfigureAwait(false));
            }
            EpubContentCollection<EpubLocalByteContentFile, EpubRemoteByteContentFile> result =
                new(local.AsReadOnly(), remote.AsReadOnly(), epubReaderOptions.ContentReaderOptions);
            return result;
        }

        private async Task<EpubRemoteTextContentFile> DownloadRemoteTextContentFile(EpubRemoteContentFileRef remoteContentFileRef)
        {
            string key = remoteContentFileRef.Key;
            EpubContentType contentType = remoteContentFileRef.ContentType;
            string contentMimeType = remoteContentFileRef.ContentMimeType;
            string? content = null;
            if (epubReaderOptions.ContentDownloaderOptions != null && epubReaderOptions.ContentDownloaderOptions.DownloadContent)
            {
                content = await remoteContentFileRef.DownloadContentAsTextAsync().ConfigureAwait(false);
            }
            return new(key, contentType, contentMimeType, content);
        }

        private async Task<EpubRemoteByteContentFile> DownloadRemoteByteContentFile(EpubRemoteContentFileRef remoteContentFileRef)
        {
            string key = remoteContentFileRef.Key;
            EpubContentType contentType = remoteContentFileRef.ContentType;
            string contentMimeType = remoteContentFileRef.ContentMimeType;
            byte[]? content = null;
            if (epubReaderOptions.ContentDownloaderOptions != null && epubReaderOptions.ContentDownloaderOptions.DownloadContent)
            {
                content = await remoteContentFileRef.DownloadContentAsBytesAsync().ConfigureAwait(false);
            }
            return new(key, contentType, contentMimeType, content);
        }
    }
}
