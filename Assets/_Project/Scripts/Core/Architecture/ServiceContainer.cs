// Contract: Kho lưu trữ tập trung các Core Service (EventBus, Economy, Save, Ads...) thay cho việc rải Static Singleton khắp nơi.
// Capabilities: Đăng ký service theo kiểu T, lấy service theo kiểu T, và dọn sạch toàn bộ khi tắt/reload Scene.
// Safety: Chặn đăng ký trùng hoặc null; báo lỗi rõ nếu lấy một service chưa từng được đăng ký.

using System;
using System.Collections.Generic;
using UnityEngine;

public class ServiceContainer
{
    private Dictionary<Type, object> services = new Dictionary<Type, object>();

    // Ràng buộc T bắt buộc phải là một class (hoặc interface)
    // eg: Khi bạn gọi Register<GameEventBus>(bus): C# tự thay hết chữ T thành GameEventBus!
    public void Register<T>(T service) where T : class
    {
        if (service == null || services.ContainsKey(typeof(T))) return;

        services[typeof(T)] = service; // key = T , obj = service
    }

    public T Get<T>() where T : class // trả về T eg: GameEventBus trả về GameEventBus
    {
        if (services.TryGetValue(typeof(T), out object service))
        {
            return service as T; // Toán tử 'as' chỉ hoạt động khi T là kiểu tham chiếu (class)
        }
        Debug.LogError("Chưa Register: " + typeof(T).Name);
        return null; // Trả về null hợp lệ nhờ có 'where T : class'
    }

    public void Clear() => services.Clear();
}
