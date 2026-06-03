using System.ComponentModel.DataAnnotations;

namespace API.Models {

   /// <summary>
   /// Dados dos clientes da loja
   /// </summary>
   public class MyUser {

      /// <summary>
      /// PK
      /// </summary>
      [Key]
      public int Id { get; set; }

      /// <summary>
      /// Nome do cliente
      /// </summary>
      public string Name { get; set; } = "";

      /// <summary>
      /// Morada do cliente
      /// </summary>
      public string? Address { get; set; } // o ? torna o atributo de preenchimento facultativo

      /// <summary>
      /// Código postal da morada do cliente
      /// </summary>
      public string? PostalCode { get; set; }

      /// <summary>
      /// País da morada do cliente
      /// </summary>
      public string? Country { get; set; }

      /// <summary>
      /// Número de contribuinte
      /// </summary>
      public string TaxNumber { get; set; } = "";

      /// <summary>
      /// Telemóvel do cliente
      /// </summary>
      public string? CellPhone { get; set; }

      /* ******************************************
       * Relacionamentos 1-N
       * ****************************************** */

      /// <summary>
      /// lista das compras de fotografias efetuadas pelo cliente
      /// </summary>
      public ICollection<Purchase> ListOfPurchase { get; set; } = [];

      /// <summary>
      /// 'nome de utilizador' do cliente, 
      /// que será utilizado para autenticação e login na aplicação
      /// Fará a 'ponte' entre os dados da autenticação e os dados do negócio
      /// </summary>
      [StringLength(50)]
      public string UserName { get; set; } = "";

   }
}
