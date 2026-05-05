

  create trigger [AppUser_Username_Trg]
  on AppUsers
  after insert
  as Begin
  declare @username nvarchar(100),
  @roleId int,
  @id int,
  @orgId int,
  @orgCode nvarchar(50);

  select @roleId=RoleId, @id=Id, @orgId=OrganizationId  from inserted
  select @orgCode=SUBSTRING(OrganizationCode,1,3)  from Organizations where OrganizationId=@orgId
  if(@roleId = 1)
  begin
  set @username = upper(concat('Sup-Admin-',@id));

  end
  else if(@roleId=2)
  begin
  set @username = upper(concat(@orgCode,'-','AD-',@id));
  end
  else if(@roleId=3)
  begin
  set @username = upper(concat(@orgCode,'-','US-',@id));
  end

  update dbo.AppUsers  set Username = @username 
  from inserted i
  where i.Id = [AppUsers].Id

  end

