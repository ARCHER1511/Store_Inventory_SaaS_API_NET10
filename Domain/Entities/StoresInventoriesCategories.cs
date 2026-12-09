namespace Domain.Entities
{
    public class StoresInventoriesCategories
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string InventoryId { get; set; } = string.Empty;
        public string? ParentCategoryId { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsActive { get; set; } = true;

        public virtual StoresInventories Inventory { get; set; } = null!;
        public virtual StoresInventoriesCategories? ParentCategory { get; set; }
        public virtual ICollection<StoresInventoriesCategories> SubCategories { get; set; } =
            new List<StoresInventoriesCategories>();
        public virtual ICollection<StoresInventoriesProducts> Products { get; set; } =
            new List<StoresInventoriesProducts>();
    }
}
