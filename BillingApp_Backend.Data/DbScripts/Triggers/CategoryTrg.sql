/***CategoryCode trigger Start***/
create trigger categoryCode_insert_trg 
  on [Categories]
  after insert
  as begin

  set nocount on;
  update [Categories] set CategoryCode = CONCAT(i.CategoryCode,'-',i.CategoryId)
  from inserted i
  where [Categories].CategoryId=i.CategoryId

  end
/***CategoryCode trigger End***/