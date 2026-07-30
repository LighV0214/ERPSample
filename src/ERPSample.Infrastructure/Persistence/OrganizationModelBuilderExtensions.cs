using Microsoft.EntityFrameworkCore;
using ERPSample.Domain.Entities;

namespace ERPSample.Infrastructure.Persistence;

internal static class OrganizationModelBuilderExtensions
{
    public static void ConfigureOrganizationModel(this ModelBuilder modelBuilder)
    {
        ConfigureOrganizationGroups(modelBuilder);
        ConfigureCompanies(modelBuilder);
        ConfigureLegalEntities(modelBuilder);
        ConfigureBusinessUnits(modelBuilder);
        ConfigureDivisions(modelBuilder);
        ConfigureDepartmentVersions(modelBuilder);
        ConfigurePositions(modelBuilder);
    }

    private static void ConfigureOrganizationGroups(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<OrganizationGroup>(entity =>
        {
            entity.ToTable("organization_groups");

            entity.HasKey(group => group.Id)
                .HasName("pk_organization_groups");

            entity.Property(group => group.Id)
                .HasColumnName("id");

            entity.Property(group => group.Code)
                .HasColumnName("code")
                .HasMaxLength(32)
                .IsRequired();

            entity.HasAlternateKey(group => group.Code)
                .HasName("ak_organization_groups_code");

            entity.Property(group => group.CreatedAt)
                .HasColumnName("created_at")
                .IsRequired();
        });

        modelBuilder.Entity<OrganizationGroupVersion>(entity =>
        {
            entity.ToTable("organization_group_versions", table =>
                table.HasCheckConstraint(
                    "ck_organization_group_versions_effective_period",
                    "effective_to IS NULL OR effective_from < effective_to"));

            entity.HasKey(version => version.Id)
                .HasName("pk_organization_group_versions");

            entity.Property(version => version.Id)
                .HasColumnName("id");

            entity.Property(version => version.GroupCode)
                .HasColumnName("group_code")
                .HasMaxLength(32)
                .IsRequired();

            entity.Property(version => version.Name)
                .HasColumnName("name")
                .HasMaxLength(160)
                .IsRequired();

            ConfigureEffectiveColumns(entity);

            entity.HasIndex(version => new { version.GroupCode, version.EffectiveFrom })
                .IsUnique()
                .HasDatabaseName("ix_organization_group_versions_group_code_effective_from");

            entity.HasOne(version => version.Group)
                .WithMany()
                .HasForeignKey(version => version.GroupCode)
                .HasPrincipalKey(group => group.Code)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_organization_group_versions_groups_group_code");
        });
    }

    private static void ConfigureCompanies(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Company>(entity =>
        {
            entity.ToTable("companies");

            entity.HasKey(company => company.Id)
                .HasName("pk_companies");

            entity.Property(company => company.Id)
                .HasColumnName("id");

            entity.Property(company => company.Code)
                .HasColumnName("code")
                .HasMaxLength(32)
                .IsRequired();

            entity.HasAlternateKey(company => company.Code)
                .HasName("ak_companies_code");

            entity.Property(company => company.CreatedAt)
                .HasColumnName("created_at")
                .IsRequired();
        });

        modelBuilder.Entity<CompanyVersion>(entity =>
        {
            entity.ToTable("company_versions", table =>
                table.HasCheckConstraint(
                    "ck_company_versions_effective_period",
                    "effective_to IS NULL OR effective_from < effective_to"));

            entity.HasKey(version => version.Id)
                .HasName("pk_company_versions");

            entity.Property(version => version.Id)
                .HasColumnName("id");

            entity.Property(version => version.CompanyCode)
                .HasColumnName("company_code")
                .HasMaxLength(32)
                .IsRequired();

            entity.Property(version => version.GroupCode)
                .HasColumnName("group_code")
                .HasMaxLength(32)
                .IsRequired();

            entity.Property(version => version.Name)
                .HasColumnName("name")
                .HasMaxLength(160)
                .IsRequired();

            ConfigureEffectiveColumns(entity);

            entity.HasIndex(version => new { version.CompanyCode, version.EffectiveFrom })
                .IsUnique()
                .HasDatabaseName("ix_company_versions_company_code_effective_from");

            entity.HasIndex(version => version.GroupCode)
                .HasDatabaseName("ix_company_versions_group_code");

            entity.HasOne(version => version.Company)
                .WithMany()
                .HasForeignKey(version => version.CompanyCode)
                .HasPrincipalKey(company => company.Code)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_company_versions_companies_company_code");

            entity.HasOne(version => version.Group)
                .WithMany()
                .HasForeignKey(version => version.GroupCode)
                .HasPrincipalKey(group => group.Code)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_company_versions_groups_group_code");
        });
    }

    private static void ConfigureLegalEntities(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<LegalEntity>(entity =>
        {
            entity.ToTable("legal_entities");

            entity.HasKey(legalEntity => legalEntity.Id)
                .HasName("pk_legal_entities");

            entity.Property(legalEntity => legalEntity.Id)
                .HasColumnName("id");

            entity.Property(legalEntity => legalEntity.Code)
                .HasColumnName("code")
                .HasMaxLength(32)
                .IsRequired();

            entity.HasAlternateKey(legalEntity => legalEntity.Code)
                .HasName("ak_legal_entities_code");

            entity.Property(legalEntity => legalEntity.CreatedAt)
                .HasColumnName("created_at")
                .IsRequired();
        });

        modelBuilder.Entity<LegalEntityVersion>(entity =>
        {
            entity.ToTable("legal_entity_versions", table =>
            {
                table.HasCheckConstraint(
                    "ck_legal_entity_versions_effective_period",
                    "effective_to IS NULL OR effective_from < effective_to");
                table.HasCheckConstraint(
                    "ck_legal_entity_versions_not_self_parent",
                    "parent_legal_entity_code IS NULL OR parent_legal_entity_code <> legal_entity_code");
            });

            entity.HasKey(version => version.Id)
                .HasName("pk_legal_entity_versions");

            entity.Property(version => version.Id)
                .HasColumnName("id");

            entity.Property(version => version.LegalEntityCode)
                .HasColumnName("legal_entity_code")
                .HasMaxLength(32)
                .IsRequired();

            entity.Property(version => version.CompanyCode)
                .HasColumnName("company_code")
                .HasMaxLength(32)
                .IsRequired();

            entity.Property(version => version.ParentLegalEntityCode)
                .HasColumnName("parent_legal_entity_code")
                .HasMaxLength(32);

            entity.Property(version => version.Name)
                .HasColumnName("name")
                .HasMaxLength(160)
                .IsRequired();

            ConfigureEffectiveColumns(entity);

            entity.HasIndex(version => new { version.LegalEntityCode, version.EffectiveFrom })
                .IsUnique()
                .HasDatabaseName("ix_legal_entity_versions_legal_entity_code_effective_from");

            entity.HasIndex(version => version.CompanyCode)
                .HasDatabaseName("ix_legal_entity_versions_company_code");

            entity.HasIndex(version => version.ParentLegalEntityCode)
                .HasDatabaseName("ix_legal_entity_versions_parent_legal_entity_code");

            entity.HasOne(version => version.LegalEntity)
                .WithMany()
                .HasForeignKey(version => version.LegalEntityCode)
                .HasPrincipalKey(legalEntity => legalEntity.Code)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_legal_entity_versions_legal_entities_legal_entity_code");

            entity.HasOne(version => version.Company)
                .WithMany()
                .HasForeignKey(version => version.CompanyCode)
                .HasPrincipalKey(company => company.Code)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_legal_entity_versions_companies_company_code");

            entity.HasOne(version => version.ParentLegalEntity)
                .WithMany()
                .HasForeignKey(version => version.ParentLegalEntityCode)
                .HasPrincipalKey(legalEntity => legalEntity.Code)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_legal_entity_versions_legal_entities_parent_legal_entity_code");
        });
    }

    private static void ConfigureBusinessUnits(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<BusinessUnit>(entity =>
        {
            entity.ToTable("business_units");

            entity.HasKey(businessUnit => businessUnit.Id)
                .HasName("pk_business_units");

            entity.Property(businessUnit => businessUnit.Id)
                .HasColumnName("id");

            entity.Property(businessUnit => businessUnit.Code)
                .HasColumnName("code")
                .HasMaxLength(32)
                .IsRequired();

            entity.HasAlternateKey(businessUnit => businessUnit.Code)
                .HasName("ak_business_units_code");

            entity.Property(businessUnit => businessUnit.CreatedAt)
                .HasColumnName("created_at")
                .IsRequired();
        });

        modelBuilder.Entity<BusinessUnitVersion>(entity =>
        {
            entity.ToTable("business_unit_versions", table =>
            {
                table.HasCheckConstraint(
                    "ck_business_unit_versions_effective_period",
                    "effective_to IS NULL OR effective_from < effective_to");
                table.HasCheckConstraint(
                    "ck_business_unit_versions_not_self_parent",
                    "parent_business_unit_code IS NULL OR parent_business_unit_code <> business_unit_code");
            });

            entity.HasKey(version => version.Id)
                .HasName("pk_business_unit_versions");

            entity.Property(version => version.Id)
                .HasColumnName("id");

            entity.Property(version => version.BusinessUnitCode)
                .HasColumnName("business_unit_code")
                .HasMaxLength(32)
                .IsRequired();

            entity.Property(version => version.CompanyCode)
                .HasColumnName("company_code")
                .HasMaxLength(32)
                .IsRequired();

            entity.Property(version => version.ParentBusinessUnitCode)
                .HasColumnName("parent_business_unit_code")
                .HasMaxLength(32);

            entity.Property(version => version.Name)
                .HasColumnName("name")
                .HasMaxLength(160)
                .IsRequired();

            ConfigureEffectiveColumns(entity);

            entity.HasIndex(version => new { version.BusinessUnitCode, version.EffectiveFrom })
                .IsUnique()
                .HasDatabaseName("ix_business_unit_versions_business_unit_code_effective_from");

            entity.HasIndex(version => version.CompanyCode)
                .HasDatabaseName("ix_business_unit_versions_company_code");

            entity.HasIndex(version => version.ParentBusinessUnitCode)
                .HasDatabaseName("ix_business_unit_versions_parent_business_unit_code");

            entity.HasOne(version => version.BusinessUnit)
                .WithMany()
                .HasForeignKey(version => version.BusinessUnitCode)
                .HasPrincipalKey(businessUnit => businessUnit.Code)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_business_unit_versions_business_units_business_unit_code");

            entity.HasOne(version => version.Company)
                .WithMany()
                .HasForeignKey(version => version.CompanyCode)
                .HasPrincipalKey(company => company.Code)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_business_unit_versions_companies_company_code");

            entity.HasOne(version => version.ParentBusinessUnit)
                .WithMany()
                .HasForeignKey(version => version.ParentBusinessUnitCode)
                .HasPrincipalKey(businessUnit => businessUnit.Code)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_business_unit_versions_business_units_parent_business_unit_code");
        });
    }

    private static void ConfigureDivisions(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Division>(entity =>
        {
            entity.ToTable("divisions");

            entity.HasKey(division => division.Id)
                .HasName("pk_divisions");

            entity.Property(division => division.Id)
                .HasColumnName("id");

            entity.Property(division => division.Code)
                .HasColumnName("code")
                .HasMaxLength(32)
                .IsRequired();

            entity.HasAlternateKey(division => division.Code)
                .HasName("ak_divisions_code");

            entity.Property(division => division.CreatedAt)
                .HasColumnName("created_at")
                .IsRequired();
        });

        modelBuilder.Entity<DivisionVersion>(entity =>
        {
            entity.ToTable("division_versions", table =>
                table.HasCheckConstraint(
                    "ck_division_versions_effective_period",
                    "effective_to IS NULL OR effective_from < effective_to"));

            entity.HasKey(version => version.Id)
                .HasName("pk_division_versions");

            entity.Property(version => version.Id)
                .HasColumnName("id");

            entity.Property(version => version.DivisionCode)
                .HasColumnName("division_code")
                .HasMaxLength(32)
                .IsRequired();

            entity.Property(version => version.CompanyCode)
                .HasColumnName("company_code")
                .HasMaxLength(32)
                .IsRequired();

            entity.Property(version => version.BusinessUnitCode)
                .HasColumnName("business_unit_code")
                .HasMaxLength(32)
                .IsRequired();

            entity.Property(version => version.Name)
                .HasColumnName("name")
                .HasMaxLength(160)
                .IsRequired();

            ConfigureEffectiveColumns(entity);

            entity.HasIndex(version => new { version.DivisionCode, version.EffectiveFrom })
                .IsUnique()
                .HasDatabaseName("ix_division_versions_division_code_effective_from");

            entity.HasIndex(version => version.CompanyCode)
                .HasDatabaseName("ix_division_versions_company_code");

            entity.HasIndex(version => version.BusinessUnitCode)
                .HasDatabaseName("ix_division_versions_business_unit_code");

            entity.HasOne(version => version.Division)
                .WithMany()
                .HasForeignKey(version => version.DivisionCode)
                .HasPrincipalKey(division => division.Code)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_division_versions_divisions_division_code");

            entity.HasOne(version => version.Company)
                .WithMany()
                .HasForeignKey(version => version.CompanyCode)
                .HasPrincipalKey(company => company.Code)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_division_versions_companies_company_code");

            entity.HasOne(version => version.BusinessUnit)
                .WithMany()
                .HasForeignKey(version => version.BusinessUnitCode)
                .HasPrincipalKey(businessUnit => businessUnit.Code)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_division_versions_business_units_business_unit_code");
        });
    }

    private static void ConfigureDepartmentVersions(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<DepartmentVersion>(entity =>
        {
            entity.ToTable("department_versions", table =>
            {
                table.HasCheckConstraint(
                    "ck_department_versions_effective_period",
                    "effective_to IS NULL OR effective_from < effective_to");
                table.HasCheckConstraint(
                    "ck_department_versions_not_self_parent",
                    "parent_department_code IS NULL OR parent_department_code <> department_code");
            });

            entity.HasKey(version => version.Id)
                .HasName("pk_department_versions");

            entity.Property(version => version.Id)
                .HasColumnName("id");

            entity.Property(version => version.DepartmentCode)
                .HasColumnName("department_code")
                .HasMaxLength(32)
                .IsRequired();

            entity.Property(version => version.CompanyCode)
                .HasColumnName("company_code")
                .HasMaxLength(32)
                .IsRequired();

            entity.Property(version => version.LegalEntityCode)
                .HasColumnName("legal_entity_code")
                .HasMaxLength(32)
                .IsRequired();

            entity.Property(version => version.BusinessUnitCode)
                .HasColumnName("business_unit_code")
                .HasMaxLength(32)
                .IsRequired();

            entity.Property(version => version.DivisionCode)
                .HasColumnName("division_code")
                .HasMaxLength(32)
                .IsRequired();

            entity.Property(version => version.ParentDepartmentCode)
                .HasColumnName("parent_department_code")
                .HasMaxLength(32);

            entity.Property(version => version.Name)
                .HasColumnName("name")
                .HasMaxLength(160)
                .IsRequired();

            ConfigureEffectiveColumns(entity);

            entity.HasIndex(version => new { version.DepartmentCode, version.EffectiveFrom })
                .IsUnique()
                .HasDatabaseName("ix_department_versions_department_code_effective_from");

            entity.HasIndex(version => version.CompanyCode)
                .HasDatabaseName("ix_department_versions_company_code");

            entity.HasIndex(version => version.LegalEntityCode)
                .HasDatabaseName("ix_department_versions_legal_entity_code");

            entity.HasIndex(version => version.BusinessUnitCode)
                .HasDatabaseName("ix_department_versions_business_unit_code");

            entity.HasIndex(version => version.DivisionCode)
                .HasDatabaseName("ix_department_versions_division_code");

            entity.HasIndex(version => version.ParentDepartmentCode)
                .HasDatabaseName("ix_department_versions_parent_department_code");

            entity.HasOne(version => version.Department)
                .WithMany()
                .HasForeignKey(version => version.DepartmentCode)
                .HasPrincipalKey(department => department.Code)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_department_versions_departments_department_code");

            entity.HasOne(version => version.Company)
                .WithMany()
                .HasForeignKey(version => version.CompanyCode)
                .HasPrincipalKey(company => company.Code)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_department_versions_companies_company_code");

            entity.HasOne(version => version.LegalEntity)
                .WithMany()
                .HasForeignKey(version => version.LegalEntityCode)
                .HasPrincipalKey(legalEntity => legalEntity.Code)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_department_versions_legal_entities_legal_entity_code");

            entity.HasOne(version => version.BusinessUnit)
                .WithMany()
                .HasForeignKey(version => version.BusinessUnitCode)
                .HasPrincipalKey(businessUnit => businessUnit.Code)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_department_versions_business_units_business_unit_code");

            entity.HasOne(version => version.Division)
                .WithMany()
                .HasForeignKey(version => version.DivisionCode)
                .HasPrincipalKey(division => division.Code)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_department_versions_divisions_division_code");

            entity.HasOne(version => version.ParentDepartment)
                .WithMany()
                .HasForeignKey(version => version.ParentDepartmentCode)
                .HasPrincipalKey(department => department.Code)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_department_versions_departments_parent_department_code");
        });
    }

    private static void ConfigurePositions(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Position>(entity =>
        {
            entity.ToTable("positions");

            entity.HasKey(position => position.Id)
                .HasName("pk_positions");

            entity.Property(position => position.Id)
                .HasColumnName("id");

            entity.Property(position => position.Code)
                .HasColumnName("code")
                .HasMaxLength(32)
                .IsRequired();

            entity.HasAlternateKey(position => position.Code)
                .HasName("ak_positions_code");

            entity.Property(position => position.CreatedAt)
                .HasColumnName("created_at")
                .IsRequired();
        });

        modelBuilder.Entity<PositionVersion>(entity =>
        {
            entity.ToTable("position_versions", table =>
                table.HasCheckConstraint(
                    "ck_position_versions_effective_period",
                    "effective_to IS NULL OR effective_from < effective_to"));

            entity.HasKey(version => version.Id)
                .HasName("pk_position_versions");

            entity.Property(version => version.Id)
                .HasColumnName("id");

            entity.Property(version => version.PositionCode)
                .HasColumnName("position_code")
                .HasMaxLength(32)
                .IsRequired();

            entity.Property(version => version.CompanyCode)
                .HasColumnName("company_code")
                .HasMaxLength(32)
                .IsRequired();

            entity.Property(version => version.DepartmentCode)
                .HasColumnName("department_code")
                .HasMaxLength(32)
                .IsRequired();

            entity.Property(version => version.Name)
                .HasColumnName("name")
                .HasMaxLength(160)
                .IsRequired();

            ConfigureEffectiveColumns(entity);

            entity.HasIndex(version => new { version.PositionCode, version.EffectiveFrom })
                .IsUnique()
                .HasDatabaseName("ix_position_versions_position_code_effective_from");

            entity.HasIndex(version => version.CompanyCode)
                .HasDatabaseName("ix_position_versions_company_code");

            entity.HasIndex(version => version.DepartmentCode)
                .HasDatabaseName("ix_position_versions_department_code");

            entity.HasOne(version => version.Position)
                .WithMany()
                .HasForeignKey(version => version.PositionCode)
                .HasPrincipalKey(position => position.Code)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_position_versions_positions_position_code");

            entity.HasOne(version => version.Company)
                .WithMany()
                .HasForeignKey(version => version.CompanyCode)
                .HasPrincipalKey(company => company.Code)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_position_versions_companies_company_code");

            entity.HasOne(version => version.Department)
                .WithMany()
                .HasForeignKey(version => version.DepartmentCode)
                .HasPrincipalKey(department => department.Code)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_position_versions_departments_department_code");
        });
    }

    private static void ConfigureEffectiveColumns<TEntity>(
        Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<TEntity> entity)
        where TEntity : class
    {
        entity.Property<DateOnly>("EffectiveFrom")
            .HasColumnName("effective_from")
            .IsRequired();

        entity.Property<DateOnly?>("EffectiveTo")
            .HasColumnName("effective_to");

        entity.Property<bool>("IsActive")
            .HasColumnName("is_active")
            .IsRequired();

        entity.Property<DateTime>("CreatedAt")
            .HasColumnName("created_at")
            .IsRequired();
    }
}
