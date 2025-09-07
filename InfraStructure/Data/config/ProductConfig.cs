using Core.Entity.Product;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InfraStructure.Data.config
{
    public class ProductConfig : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.Property(x => x.name).IsRequired();
            builder.Property(x => x.description).IsRequired();
            builder.Property(x => x.salary).IsRequired().HasPrecision(18, 2); // Use HasPrecision instead of HasColumnType
            builder.HasData(
                            new Product { Id = 1, name = "test", description = "test", salary = 11m },
                            new Product { Id = 2, name = "Widget", description = "Useful widget", salary = 19.99m },
                            new Product { Id = 3, name = "Gadget", description = "Cool gadget", salary = 29.50m });                                                           // 
                                }
    }
}
