using System.Collections.Generic;
using Smykkeskrin.model;

public interface IFeedRepository
{
    IEnumerable<Feed> GetAllFeeds();
    Feed GetFeedById(int id);
    Feed CreateFeed(Feed feed);
    void UpdateFeed(Feed feed);
    void DeleteFeed(int id);
}
