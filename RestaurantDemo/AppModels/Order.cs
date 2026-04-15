namespace RestaurantDemo.AppModels
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Order")]
    public partial class Order
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Order()
        {
            OrderMeal = new HashSet<OrderMeal>();
        }
        public bool IsNew => IdOrder == 0;
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IdOrder { get; set; }

        [Column(TypeName = "date")]
        public DateTime DateOrder { get; set; }

        [Column(TypeName = "date")]
        public DateTime? Zaberut { get; set; }

        public int RestaurantId { get; set; }

        public int UserId { get; set; }

        [Required]
        [StringLength(150)]
        public string Code { get; set; }

        public int StatusId { get; set; }

        public virtual Restaurant Restaurant { get; set; }

        public virtual Status Status { get; set; }

        public virtual User User { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<OrderMeal> OrderMeal { get; set; }
    }
}
