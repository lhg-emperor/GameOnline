using UnityEngine;
using Fusion;
using TMPro;
using UnityEngine.InputSystem;

public class Chat : NetworkBehaviour
{
   public TMP_InputField inputField;
   public GameObject Content;
   public GameObject messagePrefab;

   [Header("Simple Settings")]
   public string localUserName = "Me";
   public bool sendWithEnter = false;
   public int maxMessages = 50;
   public int maxMessageLength = 160;

   private Transform ContentTransform => Content != null ? Content.transform : null;

   private void Update()
   {
      if (!sendWithEnter || inputField == null || !inputField.isFocused)
         return;

      var keyboard = Keyboard.current;
      if (keyboard != null && (keyboard.enterKey.wasPressedThisFrame || keyboard.numpadEnterKey.wasPressedThisFrame))
         SendMessageFromInput();
   }

   public void SendMessageFromInput()
   {
      if (inputField == null)
         return;

      string message = inputField.text == null ? string.Empty : inputField.text.Trim();
      if (string.IsNullOrEmpty(message))
         return;

      if (message.Length > maxMessageLength)
         message = message.Substring(0, maxMessageLength);

      if (Runner != null && Object != null && Object.IsValid)
         RPC_AddMessage(localUserName, message);
      else
         AddMessage(localUserName, message);

      inputField.text = string.Empty;
      inputField.ActivateInputField();
   }

   // Bind this method in Button -> OnClick()
   public void OnClickSend()
   {
      SendMessageFromInput();
   }

   public void AddMessage(string sender, string message)
   {
      if (messagePrefab == null || ContentTransform == null)
      {
         Debug.LogWarning("Chat is missing Content or messagePrefab reference.");
         return;
      }

      GameObject item = Instantiate(messagePrefab, ContentTransform);
      TMP_Text textView = item.GetComponentInChildren<TMP_Text>(true);

      if (textView != null)
         textView.text = $"[{sender}] {message}";

      if (maxMessages > 0)
      {
         while (ContentTransform.childCount > maxMessages)
            Destroy(ContentTransform.GetChild(0).gameObject);
      }
   }

   [Rpc(RpcSources.All, RpcTargets.All)]
   private void RPC_AddMessage(string sender, string message)
   {
      AddMessage(sender, message);
   }

}
