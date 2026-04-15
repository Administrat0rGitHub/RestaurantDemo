namespace RestaurantDemo.AppModels
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("OrderMeal")]
    public partial class OrderMeal
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IdOrderMeal { get; set; }

        public int OrderId { get; set; }

        public int MealId { get; set; }

        public int Amount { get; set; }

        public virtual Meal Meal { get; set; }

        public virtual Order Order { get; set; }
    }
}
