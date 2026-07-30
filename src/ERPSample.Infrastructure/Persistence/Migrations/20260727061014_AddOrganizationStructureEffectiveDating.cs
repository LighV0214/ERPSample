using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERPSample.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddOrganizationStructureEffectiveDating : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("CREATE EXTENSION IF NOT EXISTS btree_gist;");

            migrationBuilder.DropForeignKey(
                name: "fk_employees_departments_department_id",
                table: "employees");

            migrationBuilder.DropIndex(
                name: "ix_employees_department_id",
                table: "employees");

            migrationBuilder.DropIndex(
                name: "ix_departments_code",
                table: "departments");

            migrationBuilder.AddColumn<string>(
                name: "department_code",
                table: "employees",
                type: "character varying(32)",
                maxLength: 32,
                nullable: true);

            migrationBuilder.Sql("""
                UPDATE employees AS employee
                SET department_code = department.code
                FROM departments AS department
                WHERE employee.department_id = department.id;
                """);

            migrationBuilder.AlterColumn<string>(
                name: "department_code",
                table: "employees",
                type: "character varying(32)",
                maxLength: 32,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(32)",
                oldMaxLength: 32,
                oldNullable: true);

            migrationBuilder.DropColumn(
                name: "department_id",
                table: "employees");

            migrationBuilder.AddUniqueConstraint(
                name: "ak_departments_code",
                table: "departments",
                column: "code");

            migrationBuilder.CreateTable(
                name: "business_units",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_business_units", x => x.id);
                    table.UniqueConstraint("ak_business_units_code", x => x.code);
                });

            migrationBuilder.CreateTable(
                name: "companies",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_companies", x => x.id);
                    table.UniqueConstraint("ak_companies_code", x => x.code);
                });

            migrationBuilder.CreateTable(
                name: "divisions",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_divisions", x => x.id);
                    table.UniqueConstraint("ak_divisions_code", x => x.code);
                });

            migrationBuilder.CreateTable(
                name: "legal_entities",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_legal_entities", x => x.id);
                    table.UniqueConstraint("ak_legal_entities_code", x => x.code);
                });

            migrationBuilder.CreateTable(
                name: "organization_groups",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_organization_groups", x => x.id);
                    table.UniqueConstraint("ak_organization_groups_code", x => x.code);
                });

            migrationBuilder.CreateTable(
                name: "positions",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_positions", x => x.id);
                    table.UniqueConstraint("ak_positions_code", x => x.code);
                });

            migrationBuilder.CreateTable(
                name: "business_unit_versions",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    business_unit_code = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    company_code = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    parent_business_unit_code = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: true),
                    name = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    effective_from = table.Column<DateOnly>(type: "date", nullable: false),
                    effective_to = table.Column<DateOnly>(type: "date", nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_business_unit_versions", x => x.id);
                    table.CheckConstraint("ck_business_unit_versions_effective_period", "effective_to IS NULL OR effective_from < effective_to");
                    table.CheckConstraint("ck_business_unit_versions_not_self_parent", "parent_business_unit_code IS NULL OR parent_business_unit_code <> business_unit_code");
                    table.ForeignKey(
                        name: "fk_business_unit_versions_business_units_business_unit_code",
                        column: x => x.business_unit_code,
                        principalTable: "business_units",
                        principalColumn: "code",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_business_unit_versions_business_units_parent_business_unit_code",
                        column: x => x.parent_business_unit_code,
                        principalTable: "business_units",
                        principalColumn: "code",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_business_unit_versions_companies_company_code",
                        column: x => x.company_code,
                        principalTable: "companies",
                        principalColumn: "code",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "division_versions",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    division_code = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    company_code = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    business_unit_code = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    name = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    effective_from = table.Column<DateOnly>(type: "date", nullable: false),
                    effective_to = table.Column<DateOnly>(type: "date", nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_division_versions", x => x.id);
                    table.CheckConstraint("ck_division_versions_effective_period", "effective_to IS NULL OR effective_from < effective_to");
                    table.ForeignKey(
                        name: "fk_division_versions_business_units_business_unit_code",
                        column: x => x.business_unit_code,
                        principalTable: "business_units",
                        principalColumn: "code",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_division_versions_companies_company_code",
                        column: x => x.company_code,
                        principalTable: "companies",
                        principalColumn: "code",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_division_versions_divisions_division_code",
                        column: x => x.division_code,
                        principalTable: "divisions",
                        principalColumn: "code",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "department_versions",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    department_code = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    company_code = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    legal_entity_code = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    business_unit_code = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    division_code = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    parent_department_code = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: true),
                    name = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    effective_from = table.Column<DateOnly>(type: "date", nullable: false),
                    effective_to = table.Column<DateOnly>(type: "date", nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_department_versions", x => x.id);
                    table.CheckConstraint("ck_department_versions_effective_period", "effective_to IS NULL OR effective_from < effective_to");
                    table.CheckConstraint("ck_department_versions_not_self_parent", "parent_department_code IS NULL OR parent_department_code <> department_code");
                    table.ForeignKey(
                        name: "fk_department_versions_business_units_business_unit_code",
                        column: x => x.business_unit_code,
                        principalTable: "business_units",
                        principalColumn: "code",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_department_versions_companies_company_code",
                        column: x => x.company_code,
                        principalTable: "companies",
                        principalColumn: "code",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_department_versions_departments_department_code",
                        column: x => x.department_code,
                        principalTable: "departments",
                        principalColumn: "code",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_department_versions_departments_parent_department_code",
                        column: x => x.parent_department_code,
                        principalTable: "departments",
                        principalColumn: "code",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_department_versions_divisions_division_code",
                        column: x => x.division_code,
                        principalTable: "divisions",
                        principalColumn: "code",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_department_versions_legal_entities_legal_entity_code",
                        column: x => x.legal_entity_code,
                        principalTable: "legal_entities",
                        principalColumn: "code",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "legal_entity_versions",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    legal_entity_code = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    company_code = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    parent_legal_entity_code = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: true),
                    name = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    effective_from = table.Column<DateOnly>(type: "date", nullable: false),
                    effective_to = table.Column<DateOnly>(type: "date", nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_legal_entity_versions", x => x.id);
                    table.CheckConstraint("ck_legal_entity_versions_effective_period", "effective_to IS NULL OR effective_from < effective_to");
                    table.CheckConstraint("ck_legal_entity_versions_not_self_parent", "parent_legal_entity_code IS NULL OR parent_legal_entity_code <> legal_entity_code");
                    table.ForeignKey(
                        name: "fk_legal_entity_versions_companies_company_code",
                        column: x => x.company_code,
                        principalTable: "companies",
                        principalColumn: "code",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_legal_entity_versions_legal_entities_legal_entity_code",
                        column: x => x.legal_entity_code,
                        principalTable: "legal_entities",
                        principalColumn: "code",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_legal_entity_versions_legal_entities_parent_legal_entity_code",
                        column: x => x.parent_legal_entity_code,
                        principalTable: "legal_entities",
                        principalColumn: "code",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "company_versions",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_code = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    group_code = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    name = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    effective_from = table.Column<DateOnly>(type: "date", nullable: false),
                    effective_to = table.Column<DateOnly>(type: "date", nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_company_versions", x => x.id);
                    table.CheckConstraint("ck_company_versions_effective_period", "effective_to IS NULL OR effective_from < effective_to");
                    table.ForeignKey(
                        name: "fk_company_versions_companies_company_code",
                        column: x => x.company_code,
                        principalTable: "companies",
                        principalColumn: "code",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_company_versions_groups_group_code",
                        column: x => x.group_code,
                        principalTable: "organization_groups",
                        principalColumn: "code",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "organization_group_versions",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    group_code = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    name = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    effective_from = table.Column<DateOnly>(type: "date", nullable: false),
                    effective_to = table.Column<DateOnly>(type: "date", nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_organization_group_versions", x => x.id);
                    table.CheckConstraint("ck_organization_group_versions_effective_period", "effective_to IS NULL OR effective_from < effective_to");
                    table.ForeignKey(
                        name: "fk_organization_group_versions_groups_group_code",
                        column: x => x.group_code,
                        principalTable: "organization_groups",
                        principalColumn: "code",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "position_versions",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    position_code = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    company_code = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    department_code = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    name = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    effective_from = table.Column<DateOnly>(type: "date", nullable: false),
                    effective_to = table.Column<DateOnly>(type: "date", nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_position_versions", x => x.id);
                    table.CheckConstraint("ck_position_versions_effective_period", "effective_to IS NULL OR effective_from < effective_to");
                    table.ForeignKey(
                        name: "fk_position_versions_companies_company_code",
                        column: x => x.company_code,
                        principalTable: "companies",
                        principalColumn: "code",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_position_versions_departments_department_code",
                        column: x => x.department_code,
                        principalTable: "departments",
                        principalColumn: "code",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_position_versions_positions_position_code",
                        column: x => x.position_code,
                        principalTable: "positions",
                        principalColumn: "code",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_employees_department_code",
                table: "employees",
                column: "department_code");

            migrationBuilder.CreateIndex(
                name: "ix_business_unit_versions_business_unit_code_effective_from",
                table: "business_unit_versions",
                columns: new[] { "business_unit_code", "effective_from" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_business_unit_versions_company_code",
                table: "business_unit_versions",
                column: "company_code");

            migrationBuilder.CreateIndex(
                name: "ix_business_unit_versions_parent_business_unit_code",
                table: "business_unit_versions",
                column: "parent_business_unit_code");

            migrationBuilder.CreateIndex(
                name: "ix_company_versions_company_code_effective_from",
                table: "company_versions",
                columns: new[] { "company_code", "effective_from" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_company_versions_group_code",
                table: "company_versions",
                column: "group_code");

            migrationBuilder.CreateIndex(
                name: "ix_department_versions_business_unit_code",
                table: "department_versions",
                column: "business_unit_code");

            migrationBuilder.CreateIndex(
                name: "ix_department_versions_company_code",
                table: "department_versions",
                column: "company_code");

            migrationBuilder.CreateIndex(
                name: "ix_department_versions_department_code_effective_from",
                table: "department_versions",
                columns: new[] { "department_code", "effective_from" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_department_versions_division_code",
                table: "department_versions",
                column: "division_code");

            migrationBuilder.CreateIndex(
                name: "ix_department_versions_legal_entity_code",
                table: "department_versions",
                column: "legal_entity_code");

            migrationBuilder.CreateIndex(
                name: "ix_department_versions_parent_department_code",
                table: "department_versions",
                column: "parent_department_code");

            migrationBuilder.CreateIndex(
                name: "ix_division_versions_business_unit_code",
                table: "division_versions",
                column: "business_unit_code");

            migrationBuilder.CreateIndex(
                name: "ix_division_versions_company_code",
                table: "division_versions",
                column: "company_code");

            migrationBuilder.CreateIndex(
                name: "ix_division_versions_division_code_effective_from",
                table: "division_versions",
                columns: new[] { "division_code", "effective_from" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_legal_entity_versions_company_code",
                table: "legal_entity_versions",
                column: "company_code");

            migrationBuilder.CreateIndex(
                name: "ix_legal_entity_versions_legal_entity_code_effective_from",
                table: "legal_entity_versions",
                columns: new[] { "legal_entity_code", "effective_from" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_legal_entity_versions_parent_legal_entity_code",
                table: "legal_entity_versions",
                column: "parent_legal_entity_code");

            migrationBuilder.CreateIndex(
                name: "ix_organization_group_versions_group_code_effective_from",
                table: "organization_group_versions",
                columns: new[] { "group_code", "effective_from" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_position_versions_company_code",
                table: "position_versions",
                column: "company_code");

            migrationBuilder.CreateIndex(
                name: "ix_position_versions_department_code",
                table: "position_versions",
                column: "department_code");

            migrationBuilder.CreateIndex(
                name: "ix_position_versions_position_code_effective_from",
                table: "position_versions",
                columns: new[] { "position_code", "effective_from" },
                unique: true);

            migrationBuilder.Sql("""
                ALTER TABLE organization_group_versions
                ADD CONSTRAINT ex_org_group_versions_code_period
                EXCLUDE USING gist (
                    group_code WITH =,
                    daterange(effective_from, COALESCE(effective_to, 'infinity'::date), '[)') WITH &&
                );
                """);

            migrationBuilder.Sql("""
                ALTER TABLE company_versions
                ADD CONSTRAINT ex_company_versions_code_period
                EXCLUDE USING gist (
                    company_code WITH =,
                    daterange(effective_from, COALESCE(effective_to, 'infinity'::date), '[)') WITH &&
                );
                """);

            migrationBuilder.Sql("""
                ALTER TABLE legal_entity_versions
                ADD CONSTRAINT ex_legal_entity_versions_code_period
                EXCLUDE USING gist (
                    legal_entity_code WITH =,
                    daterange(effective_from, COALESCE(effective_to, 'infinity'::date), '[)') WITH &&
                );
                """);

            migrationBuilder.Sql("""
                ALTER TABLE business_unit_versions
                ADD CONSTRAINT ex_business_unit_versions_code_period
                EXCLUDE USING gist (
                    business_unit_code WITH =,
                    daterange(effective_from, COALESCE(effective_to, 'infinity'::date), '[)') WITH &&
                );
                """);

            migrationBuilder.Sql("""
                ALTER TABLE division_versions
                ADD CONSTRAINT ex_division_versions_code_period
                EXCLUDE USING gist (
                    division_code WITH =,
                    daterange(effective_from, COALESCE(effective_to, 'infinity'::date), '[)') WITH &&
                );
                """);

            migrationBuilder.Sql("""
                ALTER TABLE department_versions
                ADD CONSTRAINT ex_department_versions_code_period
                EXCLUDE USING gist (
                    department_code WITH =,
                    daterange(effective_from, COALESCE(effective_to, 'infinity'::date), '[)') WITH &&
                );
                """);

            migrationBuilder.Sql("""
                ALTER TABLE position_versions
                ADD CONSTRAINT ex_position_versions_code_period
                EXCLUDE USING gist (
                    position_code WITH =,
                    daterange(effective_from, COALESCE(effective_to, 'infinity'::date), '[)') WITH &&
                );
                """);

            migrationBuilder.AddForeignKey(
                name: "fk_employees_departments_department_code",
                table: "employees",
                column: "department_code",
                principalTable: "departments",
                principalColumn: "code",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_employees_departments_department_code",
                table: "employees");

            migrationBuilder.DropTable(
                name: "business_unit_versions");

            migrationBuilder.DropTable(
                name: "company_versions");

            migrationBuilder.DropTable(
                name: "department_versions");

            migrationBuilder.DropTable(
                name: "division_versions");

            migrationBuilder.DropTable(
                name: "legal_entity_versions");

            migrationBuilder.DropTable(
                name: "organization_group_versions");

            migrationBuilder.DropTable(
                name: "position_versions");

            migrationBuilder.DropTable(
                name: "business_units");

            migrationBuilder.DropTable(
                name: "divisions");

            migrationBuilder.DropTable(
                name: "legal_entities");

            migrationBuilder.DropTable(
                name: "organization_groups");

            migrationBuilder.DropTable(
                name: "companies");

            migrationBuilder.DropTable(
                name: "positions");

            migrationBuilder.DropIndex(
                name: "ix_employees_department_code",
                table: "employees");

            migrationBuilder.DropUniqueConstraint(
                name: "ak_departments_code",
                table: "departments");

            migrationBuilder.AddColumn<Guid>(
                name: "department_id",
                table: "employees",
                type: "uuid",
                nullable: true);

            migrationBuilder.Sql("""
                UPDATE employees AS employee
                SET department_id = department.id
                FROM departments AS department
                WHERE employee.department_code = department.code;
                """);

            migrationBuilder.AlterColumn<Guid>(
                name: "department_id",
                table: "employees",
                type: "uuid",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            migrationBuilder.DropColumn(
                name: "department_code",
                table: "employees");

            migrationBuilder.CreateIndex(
                name: "ix_employees_department_id",
                table: "employees",
                column: "department_id");

            migrationBuilder.CreateIndex(
                name: "ix_departments_code",
                table: "departments",
                column: "code",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "fk_employees_departments_department_id",
                table: "employees",
                column: "department_id",
                principalTable: "departments",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
