using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema; // <--- 1. AGREGADO: Necesario para [ForeignKey]
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace GestionGastos.Models
{
    public class Ingreso
    {
        [Key]
        public int id_ingreso { get; set; }

        public int id_usuario { get; set; }

        [Required(ErrorMessage = "Debe seleccionar una categoría")]
        [Display(Name = "Categoría")]
        public int? id_categoria { get; set; }

        // --- 2. AGREGADO: ESTA ES LA PROPIEDAD QUE FALTABA ---
        // Esto permite que uses @item.Categoria.nombre en la vista
        [ForeignKey("id_categoria")]
        [ValidateNever]
        public virtual Categoria Categoria { get; set; }
        // -----------------------------------------------------

        [Required(ErrorMessage = "El monto es obligatorio")]
        [Range(0.01, double.MaxValue, ErrorMessage = "El monto debe ser mayor a 0")]
        [Display(Name = "Monto")]
        public decimal monto { get; set; }

        [StringLength(150, ErrorMessage = "La descripción no puede tener más de 150 caracteres")]
        [Display(Name = "Descripción")]
        public string? descripcion { get; set; }

        [Display(Name = "Fecha de Ingreso")]
        public DateTime fechaIngreso { get; set; } = DateTime.Now;

        // Propiedades auxiliares (está bien dejarlas)
        [ValidateNever]
        public string? NombreCategoria { get; set; }

        [ValidateNever]
        public IEnumerable<SelectListItem>? Categorias { get; set; }
    }
}