using System;
using System.Linq;
using UnityEngine.UIElements;

public class TabbedMenuController
{
	/* Define member variables*/
	private const string tabClassName = "tab";
	private const string currentlySelectedTabClassName = "currentlySelectedTab";
	private const string unselectedContentClassName = "unselectedContent";
	// Tab and tab content have the same prefix but different suffix
	// Define the suffix of the tab name
	private const string tabNameSuffix = "Tab";
	// Define the suffix of the tab content name
	private const string contentNameSuffix = "Content";

	private readonly VisualElement root = default;

    // 1. 콜백 델리게이트 정의 및 필드 추가
    public Action<int> OnTabSelected;

    public TabbedMenuController(in VisualElement root)
    {
        this.root = root;
    }

	public void RegisterTabCallbacks()
    {
		UQueryBuilder<Label> tabs = GetAllTabs();
		tabs.ForEach(RegisterTabCallbacks);
	}

	private void RegisterTabCallbacks(Label tab)
	{
		tab.RegisterCallback<ClickEvent>(TabOnClick);
	}
	/* Method for the tab on-click event: 
	   
	   - If it is not selected, find other tabs that are selected, unselect them 
	   - Then select the tab that was clicked on
	*/
	private void TabOnClick(ClickEvent evt)
	{
		Label clickedTab = evt.currentTarget as Label;
		if (!TabIsCurrentlySelected(clickedTab))
		{
			UQueryBuilder<Label> tabs = GetAllTabs();
			UQueryBuilder<Label> otherSelectedTabs =
				tabs.Where((Label tab) => tab != clickedTab && TabIsCurrentlySelected(tab));
			otherSelectedTabs.ForEach(UnselectTab);
			SelectTab(clickedTab);

            // 2. 탭 인덱스 계산 및 콜백 호출
            int tabIndex = GetTabIndex(clickedTab);
            OnTabSelected?.Invoke(tabIndex);
        }
	}

    // 3. 탭 인덱스 반환 메서드 추가
    private int GetTabIndex(Label tab)
    {
        var tabs = GetAllTabs().ToList();
        return tabs.IndexOf(tab);
    }
    
	//Method that returns a Boolean indicating whether a tab is currently selected
    private bool TabIsCurrentlySelected(in Label tab)
	{
		return tab.ClassListContains(currentlySelectedTabClassName);
	}

	private UQueryBuilder<Label> GetAllTabs()
	{
		return root.Query<Label>(className: tabClassName);
	}

	/* Method for the selected tab: 
       -  Takes a tab as a parameter and adds the currentlySelectedTab class
       -  Then finds the tab content and removes the unselectedContent class */
	private void SelectTab(in Label tab)
	{
		tab.AddToClassList(currentlySelectedTabClassName);
		VisualElement content = FindContent(tab);
		content.RemoveFromClassList(unselectedContentClassName);
	}

	/* Method for the unselected tab: 
       -  Takes a tab as a parameter and removes the currentlySelectedTab class
       -  Then finds the tab content and adds the unselectedContent class */
	private void UnselectTab(Label tab)
	{
		tab.RemoveFromClassList(currentlySelectedTabClassName);
		VisualElement content = FindContent(tab);
		content.AddToClassList(unselectedContentClassName);
	}

	// Method to generate the associated tab content name by for the given tab name
	private static string GenerateContentName(in Label tab)
	{
		int prefixLength = tab.name.Length - tabNameSuffix.Length;
		string prefix = tab.name.Substring(0, prefixLength);
		return prefix + contentNameSuffix;
	}
	// Method that takes a tab as a parameter and returns the associated content element
	private VisualElement FindContent(in Label tab)
	{
		return root.Q(GenerateContentName(tab));
	}

    public void SelectTabByIndex(int index, bool Force = false)
    {
        var tabs = GetAllTabs().ToList();
        if (index < 0 || index >= tabs.Count)
            throw new ArgumentOutOfRangeException(nameof(index), "Invalid tab index.");

        Label targetTab = tabs[index];
        if (!TabIsCurrentlySelected(targetTab) || Force)
        {
            // 현재 선택된 탭 해제
            // tabs.Where(TabIsCurrentlySelected).ForEach(UnselectTab);
            // 지정한 탭 선택
            SelectTab(targetTab);

            // 콜백 호출
            OnTabSelected?.Invoke(index);
        }
    }
}
