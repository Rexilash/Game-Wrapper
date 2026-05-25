import 'dart:convert';
import 'dart:io';

class EngineBridge {
  final String _pipePath = r'\\.\pipe\EnginePipe';

  Future<bool> sendEnginePatch({
    required int hwnd,
    required int pid,
    required int windowMode,
    required int width,
    required int height,
    required int coreMask,
    required double fps,
  }) async {
    try {
      final file = File(_pipePath);
      final sink = await file.openWrite(mode: FileMode.write);

      String payload = "$hwnd,$pid,$windowMode,$width,$height,$coreMask,$fps\n";

      sink.write(payload);
      await sink.flush();
      await sink.close();
      return true;
    } catch (e) {
      print("Failed to communicate with C++ background pipe: $e");
      return  false;
    }
  }

  Future<String?> getSystemSpecs() async {
    try {
      final file = File(_pipePath);
      
    } catch (e) {
      print("Spec request failed: $e");
      return null;
    }
  }

  Future<void> stopThrottle() async {
    try {
      final file = File(_pipePath);
      final sink = await file.openWrite(mode: FileMode.write);
      sink.write("STOP_THROTTLE\n");
      await sink.flush();
      await sink.close();
    } catch (e) {
      print("Stop command failed: $e");
    }
  }
}