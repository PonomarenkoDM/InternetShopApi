using System.ComponentModel.DataAnnotations;


namespace InternetShopApi.Contract.Requests
{
    public class UpsertProductReguest
    {
        public int ProductId { get; set; }

        [Required]
        [StringLength(255)]
        public string Title { get; set; }

        [Required]
        [StringLength(255)]
        public string Description { get; set; }

        [Required]
        public DateTime ReleaseDate { get; set; }
    }
}
