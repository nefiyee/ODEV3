using System.ServiceModel.Syndication;
using System.Xml;
using GORSEL3.Models;

namespace GORSEL3.Services;

public class NewsService
{
    public async Task<List<Haber>> GetCanliHaberler()
    {
        return await Task.Run(() =>
        {
            var haberListesi = new List<Haber>();
            string url = "https://www.hurriyet.com.tr/rss/anasayfa";

            try
            {
                using (XmlReader reader = XmlReader.Create(url))
                {
                    SyndicationFeed feed = SyndicationFeed.Load(reader);
                    foreach (var item in feed.Items)
                    {
                        haberListesi.Add(new Haber
                        {
                            Title = item.Title.Text,
                            Description = item.Summary?.Text ?? "İçerik yüklenemedi",
                            Url = item.Links.FirstOrDefault()?.Uri.ToString(),
                            ImageUrl = "https://picsum.photos/400/200"
                        });
                    }
                }
            }
            catch { }
            return haberListesi;
        });
    }
}