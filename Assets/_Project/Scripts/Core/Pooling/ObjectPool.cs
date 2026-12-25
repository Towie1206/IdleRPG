// Contract: Generic ObjectPool<T> (class C# thuần, where T : Component) dùng Queue<T> đạt O(1) cho Enemy, Projectile, VFX và Floating Damage Text.
// Capabilities: Pre-warm tạo sẵn N bản sao lúc khởi tạo, Get() lấy ra (hết thì tự tạo thêm), Return(T item) trả về ẩn đi (có chống trả trùng 2 lần), và Clear().
// Mobile Performance: Triệt tiêu Instantiate/Destroy trong trận đấu; trả thẳng kiểu T để không phải GetComponent() lặp lại.
public class ObjectPool
{
}
