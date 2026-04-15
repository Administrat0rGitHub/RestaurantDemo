namespace RestaurantDemo.AppModels
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Meal")]
    public partial class Meal
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Meal()
        {
            OrderMeal = new HashSet<OrderMeal>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IdMeal { get; set; }

        [Required]
        [StringLength(150)]
        public string Articul { get; set; }

        [Required]
        [StringLength(150)]
        public string MealName { get; set; }

        public int SizeId { get; set; }

        public int Price { get; set; }

        public int Discount { get; set; }

        public int KitchenId { get; set; }

        public int TypeId { get; set; }

        public int Promo { get; set; }

        public int Energo { get; set; }

        public int UnitOf { get; set; }

        [Required]
        [StringLength(150)]
        public string Discriptions { get; set; }

        [StringLength(150)]
        public string Photo { get; set; }

        public virtual Kitchen Kitchen { get; set; }

        public virtual Size Size { get; set; }

        public virtual Type Type { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<OrderMeal> OrderMeal { get; set; }

        [NotMapped]
        public bool IsNew => IdMeal == 0;

        public string DisplayPrice => $"Цена: {Price} руб.";
        public string DisplayDiscount => Discount > 0 ? $"Скидка {Discount}%" : "";
        public string DisplayKitchen => Kitchen?.KitchenName ?? "";
        public string DisplayType => Type?.TypeName ?? "";
    }
}
