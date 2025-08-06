// File: ProductViewModel.cs (da duoc cap nhat)

using System.Collections.ObjectModel;
using System.Windows; // De su dung MessageBox
using System.Windows.Input;

namespace QuanLySanPham
{
    public class ProductViewModel : BaseViewModel
    {
        // --- Code cu cho Products, NewProductName, NewProductPrice van giu nguyen ---
        private ObservableCollection<Product> _products;
        public ObservableCollection<Product> Products
        {
            get { return _products; }
            set { _products = value; OnPropertyChanged(); }
        }

        private string _newProductName;
        public string NewProductName
        {
            get { return _newProductName; }
            set { _newProductName = value; OnPropertyChanged(); }
        }

        private double _newProductPrice;
        public double NewProductPrice
        {
            get { return _newProductPrice; }
            set { _newProductPrice = value; OnPropertyChanged(); }
        }

        // --- Code cu cho AddProductCommand van giu nguyen ---
        public ICommand AddProductCommand { get; set; }

        // --- Phan code moi bat dau tu day ---
        public ICommand DeleteProductCommand { get; set; }


        public ProductViewModel()
        {
            // Khoi tao danh sach san pham mau (cap nhat tieng Viet co dau)
            Products = new ObservableCollection<Product>
            {
                new Product { Id = 1, Name = "Điện thoại Siêu Bền", Price = 10000000 },
                new Product { Id = 2, Name = "Laptop Gaming Khủng", Price = 25000000 },
                new Product { Id = 3, Name = "Máy tính bảng Mỏng Nhẹ", Price = 15000000 }
            };

            // Khoi tao Add command (code cu)
            AddProductCommand = new RelayCommand(AddProduct);

            // --- Phan code moi ---
            // Khoi tao Delete command
            DeleteProductCommand = new RelayCommand(DeleteProduct);
        }

        // Phuong thuc AddProduct (code cu)
        private void AddProduct(object parameter)
        {
            var newProduct = new Product
            {
                Id = Products.Count > 0 ? Products[Products.Count - 1].Id + 1 : 1,
                Name = NewProductName,
                Price = NewProductPrice
            };
            Products.Add(newProduct);
            NewProductName = string.Empty;
            NewProductPrice = 0;
        }

        // --- Phan code moi ---
        private void DeleteProduct(object parameter)
        {
            // 1. Kiem tra xem parameter co phai la mot Product khong
            if (parameter is Product productToDelete)
            {
                // 2. Hien thi hop thoai xac nhan
                var result = MessageBox.Show($"Bạn có chắc chắn muốn xóa sản phẩm '{productToDelete.Name}'?",
                                             "Xác nhận xóa",
                                             MessageBoxButton.YesNo,
                                             MessageBoxImage.Warning);

                // 3. Neu nguoi dung chon "Yes"
                if (result == MessageBoxResult.Yes)
                {
                    // 4. Xoa san pham khoi danh sach
                    Products.Remove(productToDelete);
                }
            }
        }
    }
}