using Database.Model;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

public class UIMenu : MonoBehaviour
{
    [SerializeField] private Transform _categoryContent;
    [SerializeField] private GameObject _categoryItemPrefab;
    [SerializeField] private ToggleGroup _categoryItemGroup;

    [SerializeField] private Transform _menuContent;
    [SerializeField] private GameObject _menuItemPrefab;

    [SerializeField] private MenuInspector _menuInspector;

    [SerializeField] private Button _payButton;
    [SerializeField] private UIPayInput _payInput;

    public static UIMenu current;

    public static class MenuData
    {
        public static List<MenuItem> data = new List<MenuItem>();

        public static MenuItem GetMenuItemById(int id)
        {
            return data.SingleOrDefault(item => item.id == id);
        }
    }

    public static class MenuCategoryData
    {
        public static MenuItemCategory selected;
        public static int? currentPage = 1;
        public static int? rowPerPage = 10;
        public static int? maxPage = 1;
    }

    protected void Awake()
    {
        if (current)
        {
            Destroy(gameObject);
            return;
        }

        current = this;

        Init();
    }

    private async void Init()
    {
        AddListener();
        ResetData();
        await RefreshMenuCategory();
        await GetAllMenu();
    }

    private async Task GetAllMenu()
    {
        API.APIResponse<API.Customer.MenuItemResponse> res = await API.Customer.GetMenu();

        if (res != null)
        {
            if (res.success)
            {
                MenuData.data = res.data.items;
                RefreshMenu();
            }
            else
            {
                UIDialog.Show(res.error.message);
            }
        }
    }

    private void AddListener()
    {
        _payButton.onClick.AddListener(OnClickPay);
    }

    private void OnClickPay()
    {
        _payInput.gameObject.SetActive(true);
    }

    private void ResetData()
    {
        MenuCategoryData.selected = null;
        MenuCategoryData.currentPage = 1;
        MenuCategoryData.rowPerPage = 10;
        MenuCategoryData.maxPage = 1;
    }

    public void SelectMenu(MenuItem menuItem)
    {
        _menuInspector.Setup(menuItem);
    }

    public void SelectMenuCategory(MenuItemCategory category)
    {
        MenuCategoryData.selected = category;
        RefreshMenu();
    }

    public async Task RefreshMenuCategory()
    {
        API.APIResponse<API.Customer.MenuItemCategoryResponse> res = await API.Customer.GetMenuCategory(MenuCategoryData.currentPage, MenuCategoryData.rowPerPage);

        if (res != null)
        {
            if (res.success)
            {
                MenuCategoryData.currentPage = res.data.currentPage;
                MenuCategoryData.rowPerPage = res.data.rowPerPage;
                MenuCategoryData.maxPage = res.data.maxPage;

                //_nextPageButton.gameObject.SetActive(MenuCategoryData.currentPage < MenuCategoryData.maxPage);
                //_previousPageButton.gameObject.SetActive(MenuCategoryData.currentPage > 1);

                foreach (Transform t in _categoryContent)
                {
                    Destroy(t.gameObject);
                }

                foreach (MenuItemCategory menuItemCategory in res.data.items)
                {
                    GameObject obj = Instantiate(_categoryItemPrefab, _categoryContent);

                    if (obj.TryGetComponent(out CategoryToggle mio))
                    {
                        mio.Setup(menuItemCategory, _categoryItemGroup);
                    }
                }

                _categoryContent.GetChild(0).GetComponent<Toggle>().isOn = true;
                RefreshMenu();
            }
            else
            {
                UIDialog.Show(res.error.message);
            }
        }

        await new WaitForEndOfFrame();
        LayoutRebuilder.ForceRebuildLayoutImmediate(_categoryContent.GetComponent<RectTransform>());
    }
    public void RefreshMenu()
    {
        foreach (Transform t in _menuContent)
        {
            Destroy(t.gameObject);
        }

        foreach (MenuItem menuItem in MenuData.data.Where(item => item.categoryId == MenuCategoryData.selected.id))
        {
            GameObject obj = Instantiate(_menuItemPrefab, _menuContent);

            if (obj.TryGetComponent(out MenuItemObject mio))
            {
                mio.Setup(menuItem);
            }
        }
    }
}
