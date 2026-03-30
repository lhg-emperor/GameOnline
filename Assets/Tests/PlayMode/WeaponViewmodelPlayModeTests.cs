using System.Collections;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class WeaponViewmodelPlayModeTests
{
    private GameObject _go;
    private MonoBehaviour _controller;
    private System.Type _controllerType;

    [SetUp]
    public void SetUp()
    {
        _controllerType = System.AppDomain.CurrentDomain
            .GetAssemblies()
            .Select(a => a.GetType("WeaponViewmodelController"))
            .FirstOrDefault(t => t != null);

        Assert.IsNotNull(_controllerType, "Khong tim thay type WeaponViewmodelController trong cac assembly da load.");

        _go = new GameObject("WeaponViewmodelController_PlayMode_Test");
        _controller = (MonoBehaviour)_go.AddComponent(_controllerType);
    }

    [TearDown]
    public void TearDown()
    {
        if (_go != null)
            Object.DestroyImmediate(_go);
    }

    [UnityTest]
    public IEnumerator Configure_Assigns_All_Fields_PlayMode()
    {
        var hipPos = new Vector3(0.3f, -0.2f, 0.5f);
        var hipEuler = new Vector3(1f, 2f, 3f);
        var firePos = new Vector3(0f, -0.18f, 0.36f);
        var fireEuler = new Vector3(4f, 5f, 6f);
        var aimPos = new Vector3(0.01f, -0.1f, 0.2f);
        var aimEuler = new Vector3(7f, 8f, 9f);

        MethodInfo configureMethod = _controllerType.GetMethod("Configure");
        Assert.IsNotNull(configureMethod, "Khong tim thay method Configure.");

        configureMethod.Invoke(_controller, new object[]
        {
            hipPos,
            hipEuler,
            firePos,
            fireEuler,
            aimPos,
            aimEuler,
            10f,
            11f,
            0.01f,
            0.02f,
            0.03f,
            1.2f,
            1.4f,
            5.5f,
            0.1f,
            0.2f,
            0.3f,
            6f
        });

        yield return null;

        Assert.AreEqual(hipPos, ReadField<Vector3>("hipLocalPosition"));
        Assert.AreEqual(hipEuler, ReadField<Vector3>("hipLocalEulerAngles"));
        Assert.AreEqual(firePos, ReadField<Vector3>("fireLocalPosition"));
        Assert.AreEqual(fireEuler, ReadField<Vector3>("fireLocalEulerAngles"));
        Assert.AreEqual(aimPos, ReadField<Vector3>("aimLocalPosition"));
        Assert.AreEqual(aimEuler, ReadField<Vector3>("aimLocalEulerAngles"));
    }

    [UnityTest]
    public IEnumerator OnEnable_Sets_Transform_To_Hip_Pose_PlayMode()
    {
        WriteField("hipLocalPosition", new Vector3(0.25f, -0.2f, 0.55f));
        WriteField("hipLocalEulerAngles", new Vector3(0f, 180f, 0f));

        _controller.enabled = false;
        _controller.enabled = true;

        yield return null;

        Assert.That(_controller.transform.localPosition, Is.EqualTo(ReadField<Vector3>("hipLocalPosition")));

        var expectedEuler = Quaternion.Euler(ReadField<Vector3>("hipLocalEulerAngles")).eulerAngles;
        var actualEuler = _controller.transform.localRotation.eulerAngles;
        Assert.That(Mathf.DeltaAngle(actualEuler.x, expectedEuler.x), Is.EqualTo(0f).Within(0.1f));
        Assert.That(Mathf.DeltaAngle(actualEuler.y, expectedEuler.y), Is.EqualTo(0f).Within(0.1f));
        Assert.That(Mathf.DeltaAngle(actualEuler.z, expectedEuler.z), Is.EqualTo(0f).Within(0.1f));
    }

    private T ReadField<T>(string fieldName)
    {
        FieldInfo field = _controllerType.GetField(fieldName, BindingFlags.Instance | BindingFlags.Public);
        Assert.IsNotNull(field, $"Khong tim thay field {fieldName}.");
        return (T)field.GetValue(_controller);
    }

    private void WriteField(string fieldName, object value)
    {
        FieldInfo field = _controllerType.GetField(fieldName, BindingFlags.Instance | BindingFlags.Public);
        Assert.IsNotNull(field, $"Khong tim thay field {fieldName}.");
        field.SetValue(_controller, value);
    }
}
