namespace RestaurantDemo.AppModels
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data;
    using System.Data.Entity.Spatial;

    [Table("User")]
    public partial class User
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public User()
        {
            Order = new HashSet<Order>();
        }
        [NotMapped]
        public bool IsAdmin => RoleId == 1;

        [NotMapped]
        public bool IsManager => RoleId == 2;

        [NotMapped]
        public bool IsCustomer => RoleId == 3;

        // ¬озвращает строку роли из св€занной таблицы Role
        [NotMapped]
        public string RoleName => Role?.RoleName ?? "";
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IdUser { get; set; }

        public int RoleId { get; set; }

        [Required]
        [StringLength(150)]
        public string UserFIO { get; set; }

        [Required]
        [StringLength(150)]
        public string Login { get; set; }

        [Required]
        [StringLength(150)]
        public string Password { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Order> Order { get; set; }

        public virtual Role Role { get; set; }
    }
}
