namespace WorkManagement.Services.Interfaces
{
	public interface IRenderViewService
	{
		Task<string> RenderToStringAsync(string viewName, object model);
	}
}
