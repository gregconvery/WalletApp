package com.walletapp.ui.components

import androidx.compose.foundation.layout.Column
import androidx.compose.foundation.layout.fillMaxWidth
import androidx.compose.foundation.layout.height
import androidx.compose.foundation.layout.padding
import androidx.compose.material3.Card
import androidx.compose.material3.CardDefaults
import androidx.compose.material3.MaterialTheme
import androidx.compose.material3.Text
import androidx.compose.runtime.Composable
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.unit.dp
import com.google.zxing.BarcodeFormat
import com.google.zxing.MultiFormatWriter
import androidx.compose.foundation.Image
import androidx.compose.ui.graphics.asImageBitmap

@Composable
fun BarcodeDisplay(
    barcodeValue: String,
    modifier: Modifier = Modifier
) {
    Card(
        modifier = modifier.padding(8.dp),
        colors = CardDefaults.cardColors(
            containerColor = MaterialTheme.colorScheme.surface
        )
    ) {
        Column(
            modifier = Modifier
                .fillMaxWidth()
                .padding(16.dp),
            horizontalAlignment = Alignment.CenterHorizontally
        ) {
            try {
                val writer = MultiFormatWriter()
                val bitMatrix = writer.encode(barcodeValue, BarcodeFormat.CODE_128, 300, 100)
                val bitmap = android.graphics.Bitmap.createBitmap(
                    bitMatrix.width,
                    bitMatrix.height,
                    android.graphics.Bitmap.Config.RGB_565
                ).apply {
                    for (x in 0 until bitMatrix.width) {
                        for (y in 0 until bitMatrix.height) {
                            setPixel(
                                x,
                                y,
                                if (bitMatrix[x, y]) android.graphics.Color.BLACK else android.graphics.Color.WHITE
                            )
                        }
                    }
                }
                Image(
                    bitmap = bitmap.asImageBitmap(),
                    contentDescription = "Barcode",
                    modifier = Modifier
                        .fillMaxWidth()
                        .height(100.dp)
                )
            } catch (e: Exception) {
                Text("Error generating barcode")
            }
            Text(
                barcodeValue,
                style = MaterialTheme.typography.bodySmall,
                modifier = Modifier.padding(top = 8.dp)
            )
        }
    }
}
