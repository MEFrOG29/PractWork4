public static class NotificationExtensions
{
    static IEnumerable<Notification> FilterAndSort(
        IEnumerable<Notification> notifications,
        NotificationFilterOptions options)
    {
        if (notifications == null)
            throw new ArgumentNullException(nameof(notifications));

        if (options == null)
            throw new ArgumentNullException(nameof(options));

        var filteredNotifications = notifications;

        if (options.IsRead.HasValue)
        {
            filteredNotifications = filteredNotifications.Where(n => n.IsRead == options.IsRead.Value);
        }

        if (options.Types != null && options.Types.Length > 0)
        {
            filteredNotifications = filteredNotifications.Where(n => options.Types.Contains(n.Type));
        }

        if (!string.IsNullOrWhiteSpace(options.SearchText))
        {
            var searchText = options.SearchText.ToLowerInvariant();
            filteredNotifications = filteredNotifications.Where(n =>
                (n.Title != null && n.Title.ToLowerInvariant().Contains(searchText)) ||
                (n.Content != null && n.Content.ToLowerInvariant().Contains(searchText)));
        }

        if (options.MinPriority.HasValue)
        {
            filteredNotifications = filteredNotifications.Where(n => n.Priority >= options.MinPriority.Value);
        }

        IOrderedEnumerable<Notification> sortedNotifications;

        switch (options.SortBy)
        {
            case SortNotificationBy.Date:
                sortedNotifications = options.Descending
                    ? filteredNotifications.OrderByDescending(n => n.CreatedAt)
                    : filteredNotifications.OrderBy(n => n.CreatedAt);
                break;

            case SortNotificationBy.Priority:
                sortedNotifications = options.Descending
                    ? filteredNotifications.OrderByDescending(n => n.Priority)
                    : filteredNotifications.OrderBy(n => n.Priority);
                break;

            case SortNotificationBy.Title:
                sortedNotifications = options.Descending
                    ? filteredNotifications.OrderByDescending(n => n.Title)
                    : filteredNotifications.OrderBy(n => n.Title);
                break;

            case null:
                return filteredNotifications;

            default:
                throw new ArgumentException($"Unknown sort option: {options.SortBy}");
        }

        return sortedNotifications;
    }

}
