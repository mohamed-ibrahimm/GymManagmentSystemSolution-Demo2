using GymManagmentDAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagmentDAL.Data.Configrations
{
	internal class GymUserConfigration<T> : IEntityTypeConfiguration<T> where T : GymUser
	{
		public void Configure(EntityTypeBuilder<T> builder)
		{
			builder.Property(X => X.Name).HasColumnType("varchar").HasMaxLength(50);
			builder.Property(X => X.Email).HasColumnType("varchar").HasMaxLength(100);
			builder.Property(X => X.phone).HasColumnType("varchar").HasMaxLength(11);

			builder.ToTable(tb =>
			{
				tb.HasCheckConstraint("GymUserValidEmailCheck", "Email LIKE '_%@_%._%'");
				tb.HasCheckConstraint("GymUserValidphoneCheck", "phone LIKE '01%' AND phone NOT LIKE '%[^0-9]%'");



			});

			builder.HasIndex(x => x.Email).IsUnique();
			builder.HasIndex(x => x.phone).IsUnique();

			builder.OwnsOne(x => x.Address, adressbuilder =>
			{
				adressbuilder.Property(x=>x.Street).HasColumnName("Street").HasColumnType("varchar")
				.HasMaxLength(30);
				adressbuilder.Property(x => x.City).HasColumnName("City").HasColumnType("varchar")
			.HasMaxLength(30);
				adressbuilder.Property(x => x.BuildingNumber).HasColumnName("BuildingNumber");


			});



		}
	}
}
