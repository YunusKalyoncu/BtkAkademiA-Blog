namespace BtkAkademiAİBlog.WebApi.Entities
{
    public class TradingVideo
    {
        public int TradingVideoID { get; set; }
        public string TradingTittle { get; set; }
        public string ThumbnailImageUrl { get; set; }
        public DateTime CreatedData { get; set; }
        public string EmbedVideoUrl { get; set; }
    }
}
