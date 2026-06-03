namespace API.Models.ViewModels {

   /// <summary>
   /// DTO (Data Transfer Object) para representar os dados de uma compra, 
   /// incluindo informações do comprador e da lista de fotografias associadas 
   /// à compra.
   /// </summary>
   public class PurchaseDTO {

      public int PurchaseId { get; set; }
      public DateTime PurchaseDate { get; set; }
      public string State { get; set; } = "";
      public string BuyerName { get; set; } = "";
      public List<PhotoDTO> Photos { get; set; } = new List<PhotoDTO>();

      public class PhotoDTO {
         public int PhotoId { get; set; }
         public string Name { get; set; } = "";
      }
   }
}


/* Atributos nesta DTO
 * - id da compra
 * - data da compra
 * - estado da compra
 * - nome do comprador
 * - lista de fotografias associadas à compra (id e nome da fotografia)
 */




