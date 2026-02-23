namespace Elsa.Services
{
    public interface IBookmark
    {
        /// <summary>
        /// Compares this bookmark instance with another to check, if the values are equal for the function of the bookmark.
        /// </summary>
        /// <returns><see langword="null"/> if default and no specific compare is done, false if not equal and true otherwise.</returns>
#if !NETSTANDARD2_0
        bool? Compare(IBookmark bookmark) => null;
#endif
    }

#if NETSTANDARD2_0
    public static class BookmarkCompareExtensions
    {
        public static bool? Compare(this IBookmark bookmark, IBookmark other) => null;
    }
#endif
}
