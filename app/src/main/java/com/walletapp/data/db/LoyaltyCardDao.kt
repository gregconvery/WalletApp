package com.walletapp.data.db

import androidx.room.*
import com.walletapp.data.models.LoyaltyCard
import kotlinx.coroutines.flow.Flow

@Dao
interface LoyaltyCardDao {
    @Query("SELECT * FROM loyalty_cards ORDER BY lastUsed DESC")
    fun getAllCards(): Flow<List<LoyaltyCard>>

    @Query("SELECT * FROM loyalty_cards WHERE id = :id")
    fun getCardById(id: String): Flow<LoyaltyCard?>

    @Query("SELECT * FROM loyalty_cards WHERE cardNumber = :cardNumber")
    suspend fun getCardByNumber(cardNumber: String): LoyaltyCard?

    @Insert(onConflict = OnConflictStrategy.REPLACE)
    suspend fun insertCard(card: LoyaltyCard)

    @Update
    suspend fun updateCard(card: LoyaltyCard)

    @Delete
    suspend fun deleteCard(card: LoyaltyCard)

    @Query("DELETE FROM loyalty_cards")
    suspend fun deleteAllCards()
}
