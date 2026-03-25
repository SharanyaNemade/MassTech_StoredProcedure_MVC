create proc sp_SaveEmp
@Name varchar(100),
@Salary decimal(9,2),
@Mid int
as
begin
	insert into emps values(@Name, @Salary, @Mid);
end


create proc sp_FetchEmp
as
begin
select e.eid, e.ename, e.esalary, m.mname, m.mid from emps e inner join managers m on e.mid = m.mid;
end