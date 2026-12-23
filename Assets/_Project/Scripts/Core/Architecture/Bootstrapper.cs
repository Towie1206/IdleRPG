// Contract: Điểm khởi chạy duy nhất của game (đặt trên 1 GameObject trong Scene Bootstrap.unity, kế thừa MonoBehaviour).
// Responsibilities: Khóa 60 FPS cho Mobile, khởi tạo ServiceContainer & các core service (GameEventBus), giữ sống qua các Scene (DontDestroyOnLoad), rồi load Scene Gameplay.
// Safety: Chống tạo trùng khi quay lại Scene Bootstrap; dọn sạch EventBus và ServiceContainer trong OnDestroy() để diệt tận gốc lỗi Singleton Zombie.
using UnityEngine;
using UnityEngine.SceneManagement;

public class Bootstrapper : MonoBehaviour
{
    private static Bootstrapper instance; // Giữ bản gốc duy nhất để chống tạo trùng
    public static ServiceContainer Services { get; private set; } // Cửa truy cập tủ service duy nhất cho các Scene sau
    [SerializeField] private string sceneName = "Gameplay"; // Tên Scene chơi game sẽ tự chuyển tới sau khi khởi tạo xong

    private void Awake()
    {
        // Nếu đã có Bootstrapper bản gốc đang sống thì hủy ngay bản thừa này
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject); // Giữ object này sống xuyên qua lúc đổi Scene

        Application.targetFrameRate = 60; // Khóa 60 FPS ổn định cho Mobile (Android mặc định hay chạy 30 FPS)

        Services = new ServiceContainer(); // Tạo tủ chứa các hệ thống lõi

        GameEventBus gameEventBus = new GameEventBus(); // Tạo loa phát sự kiện duy nhất của game
        HeroStatSystem statSystem = new HeroStatSystem(gameEventBus);

        Services.Register<GameEventBus>(gameEventBus); // Cất loa phát sự kiện vào tủ để nơi khác lấy ra dùng
        Services.Register<HeroStatSystem>(statSystem);
    }

    private void Start()
    {
        // Chỉ chuyển cảnh nếu hiện tại chưa ở sẵn trong Scene Gameplay
        if (SceneManager.GetActiveScene().name != sceneName) SceneManager.LoadScene(sceneName);
    }

    private void OnDestroy()
    {
        // Chỉ dọn tủ khi CHÍNH bản gốc bị hủy (tránh bản thừa bị Destroy trong Awake xóa nhầm đồ của bản gốc)
        if (instance == this)
        {
            Services?.Get<GameEventBus>()?.Clear();
            Services?.Clear(); // Xóa sạch danh sách trong tủ
            Services = null;   // Cắt tham chiếu tới tủ cũ
            instance = null;  // Xóa tham chiếu bản gốc (diệt lỗi Singleton Zombie)
        }
    }
}
