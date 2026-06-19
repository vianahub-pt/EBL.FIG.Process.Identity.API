EXEC sp_set_session_context @key=N'IsSuperAdmin', @value=1;
select * from dbo.Tenants;
select * from dbo.Apps;
select * from dbo.JobDefinitions;
select * from dbo.Roles;			-- 7
select * from dbo.Resources;		-- 27
select * from dbo.Actions;			-- 18
select * from dbo.Users;
select * from dbo.UserRoles;
select * from dbo.RolePermissions;
select * from dbo.JwtKeys;
select * from dbo.RefreshTokens;
select * from dbo.PasswordResetTokens;

