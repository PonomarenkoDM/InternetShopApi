using System.ComponentModel.DataAnnotations;


namespace InternetShopApi.Contract.Responses
{
    public class ProductResponse
    {
        public int ProductId { get; set; }

        public string Title { get; set; }

        public string Description { get; set; }

        public DateTime ReleaseDate { get; set; }
    }
}
