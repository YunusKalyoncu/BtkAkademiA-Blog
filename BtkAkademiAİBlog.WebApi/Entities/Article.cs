namespace BtkAkademiAİBlog.WebApi.Entities
{
    public class Article
    {
        public int ArticleID { get; set; }
        public string ArticleTitle { get; set; }
        public string CoverImageUrl { get; set; }
        public string MainImageUrl { get; set; }
        public string ArticleContent { get; set; }
        public string CreatedDate { get; set; }
    }
}
