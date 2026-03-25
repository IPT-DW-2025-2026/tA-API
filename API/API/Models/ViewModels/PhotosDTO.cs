using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace API.Models.ViewModels {

   /// <summary>
   /// dados das Fotografias
   /// </summary>
   public class PhotosDTO {

      /// <summary>
      /// PK
      /// </summary>
      public int Id { get; set; }

      /// <summary>
      /// nome associado à fotografia
      /// </summary>
      public string Title { get; set; } = string.Empty;

      /// <summary>
      /// descrição (opcional) da fotografia
      /// </summary>
      public string? Description { get; set; }

      /// <summary>
      /// nome do ficheiro que contém a fotografia
      /// </summary>
      public string Image { get; set; } = ""; // <=> string.Empty;

      /// <summary>
      /// nome da Categoria da fotografia
      /// </summary>
      public string Category { get; set; } = "";
    

   }

}
