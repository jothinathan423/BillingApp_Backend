

  create trigger [MenuItems_MenuItemCode_Trg]
  on MenuItems
  after insert
  as Begin
  declare @MenuItemCode nvarchar(100),
  @catId int;

  select @catId=CategoryId  from inserted

  select @MenuItemCode = SUBSTRING(CategoryCode, 1, CHARINDEX('-', CategoryCode, CHARINDEX('-', CategoryCode) + 1) - 1)
 from Categories where CategoryId = @catId

   
  
  update MenuItems set MenuItemCode = UPPER(CONCAT(SUBSTRING(i.ItemName,1,3),'-',@MenuItemCode,'-','ITEM-',i.MenuItemId)) 
  from inserted i
  where i.MenuItemId = MenuItems.MenuItemId

  end

